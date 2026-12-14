-- =============================================================================
-- GAZİDEN — FAZ 4: Benzersiz İfade İndeksleri ve Erişim İndeksleri (03_indexes.sql)
-- =============================================================================
-- Amaç      : Metin normalizasyonlu benzersizlik indeksleri (6 adet) ve
--             gerçek sorgu/FK erişim ihtiyaçlarına yönelik başlangıç indeksleri.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/03_indexes.sql
--
-- Metin Normalizasyonu ve Türkçe Karşılaştırma Stratejisi:
--   1. users.email: RFC/ASCII e-posta benzersizliği için LOWER(BTRIM(email)).
--   2. Katalog ve konum adları (brands, vehicle_models, vehicle_categories,
--      cities, districts): PostgreSQL sunucu locale'inden bağımsız (en_US, C.UTF-8
--      veya tr_TR fark etmeksizin) tutarlı Türkçe I/İ/ı/i katlaması ve
--      InMemoryVehicleCatalogStore.NormalizeCatalogName uyumu için:
--        LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi'))
--      Bu ifade IMMUTABLE olup Unicode NFC, kenar boşluğu temizliği, çoklu boşluk
--      daraltma ve Türkçe noktalı/noktasız I katlamasını garanti eder.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- BÖLÜM 1: METİN NORMALİZASYONLU UNIQUE İNDEKSLER (9 benzersizlik kuralının 6'sı)
-- (Diğer 3 kural 02_constraints.sql içindeki UNIQUE kısıtlarıyla otomatik indekslenir:
--  uq_cities_plate_code, uq_listings_vehicle_id, uq_listing_images_listing_order)
-- =============================================================================

-- 1. users.email (case-insensitive)
CREATE UNIQUE INDEX uidx_users_email_lower
    ON users (LOWER(BTRIM(email)));

-- 2. brands.name (Türkçe normalize benzersiz)
CREATE UNIQUE INDEX uidx_brands_name_tr_norm
    ON brands (LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi')));

-- 3. vehicle_models(brand_id, name) (aynı marka altında Türkçe normalize benzersiz)
CREATE UNIQUE INDEX uidx_vehicle_models_brand_name_tr_norm
    ON vehicle_models (
        brand_id,
        LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi'))
    );

-- 4. vehicle_categories.name (Türkçe normalize benzersiz)
CREATE UNIQUE INDEX uidx_vehicle_categories_name_tr_norm
    ON vehicle_categories (LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi')));

-- 5. cities.name (Türkçe normalize benzersiz)
CREATE UNIQUE INDEX uidx_cities_name_tr_norm
    ON cities (LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi')));

-- 6. districts(city_id, name) (aynı şehir altında Türkçe normalize benzersiz)
CREATE UNIQUE INDEX uidx_districts_city_name_tr_norm
    ON districts (
        city_id,
        LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi'))
    );

-- =============================================================================
-- BÖLÜM 2: SORGULAMA VE FOREIGN KEY ERİŞİM İNDEKSLERİ
-- =============================================================================
-- Bilinçli olarak OLUŞTURULMAYAN indeksler:
--   - vehicle_models(brand_id): uidx_vehicle_models_brand_name_tr_norm indeksinin
--     öncü sütunu (leading column) zaten brand_id olduğundan ek indeks gereksizdir.
--   - districts(city_id): uidx_districts_city_name_tr_norm indeksinin öncü sütunu
--     zaten city_id olduğundan ek indeks gereksizdir.
--   - listing_images(listing_id): uq_listing_images_listing_order(listing_id, display_order)
--     öncü sütunu listing_id olduğundan ek indeks gereksizdir.
--   - listings(vehicle_id): uq_listings_vehicle_id zaten benzersiz indeks oluşturur.
--   - users(role) ve users(status) ayrı tekil indeksler: düşük kardinalite (2 değer)
--     nedeniyle tekil indeksler yerine birleşik (role, status) indeksi tercih edilmiştir.
--   - vehicles(category_id): başlangıçta tek kategori ('Otomobil') bulunduğundan
--     düşük seçicilik nedeniyle şimdilik bağımsız indeks eklenmemiştir.
-- =============================================================================

-- Kullanıcı rol/durum dağılımı ve aktif yönetici sayımı (son aktif admin kontrolü dahil)
CREATE INDEX idx_users_role_status
    ON users (role, status);

-- Taşıt modeli bazlı JOIN, katalog silme kontrolü ve marka/model raporları
CREATE INDEX idx_vehicles_model_id
    ON vehicles (model_id);

-- Model yılı aralığı filtreleme ve model yılına göre fiyat analizi raporu
CREATE INDEX idx_vehicles_model_year
    ON vehicles (model_year);

-- Kullanıcının kendi ilanları (MyListingsControl) ve kullanıcı silme öncesi FK kontrolü
CREATE INDEX idx_listings_owner_id
    ON listings (owner_id);

-- Konum (şehir/ilçe) bazlı filtreleme ve raporlama JOIN'leri
CREATE INDEX idx_listings_district_id
    ON listings (district_id);

-- İlan görünürlük adayı + varsayılan yeniye göre sıralama (partial index):
-- Not: Merkezi görünürlük kuralı ayrıca users.status = 'Active' koşuluna da bağlıdır;
--      bu partial index yalnızca listings tarafındaki Active + Unrestricted aday kümesini daraltır.
CREATE INDEX idx_listings_active_unrestricted_created_at
    ON listings (created_at DESC)
    WHERE status = 'Active' AND moderation_status = 'Unrestricted';

-- İlan fiyat sıralaması ve fiyat aralığı sorguları (HomeControl + fiyat raporları)
CREATE INDEX idx_listings_price
    ON listings (price);

-- İlan durum ve moderasyon sekmeleri / rapor filtreleri (ListingManagementControl)
CREATE INDEX idx_listings_status_moderation
    ON listings (status, moderation_status);

-- İlan bazında favori sayımı ve "En Çok Favoriye Alınan İlanlar" raporu
-- (pk_favorites (user_id, listing_id) yalnızca user_id öncelikli erişimi karşılar)
CREATE INDEX idx_favorites_listing_id
    ON favorites (listing_id);

-- İlan moderasyon geçmişini kronolojik sırayla okuma ve ilan silme CASCADE kontrolü
CREATE INDEX idx_moderation_history_listing_created_at
    ON moderation_history (listing_id, created_at DESC);

-- Yönetici bazlı moderasyon sorguları ve yönetici silme RESTRICT kontrolü
CREATE INDEX idx_moderation_history_admin_id
    ON moderation_history (admin_id);

COMMIT;
