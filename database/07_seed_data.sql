-- =============================================================================
-- GAZİDEN — FAZ 4: Referans Bütünlüğüne Uygun Sentetik Başlangıç Verileri (07_seed_data.sql)
-- =============================================================================
-- Amaç      : 12 marka, 48 model, 1 kategori, 7 şehir, 26 ilçe, 18 kullanıcı
--             (2 aktif yönetici, 1 pasif standart kullanıcı, 10 tamamlanan sentetik
--             sahip dahil), 18 taşıt, 18 ilan, 7 favori, 19 temsili PNG fotoğrafı
--             ve 3 tutarlı moderasyon geçmişi kaydının eklenmesi ve identity
--             sequence değerlerinin senkronize edilmesi.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/07_seed_data.sql
--
-- ÖNEMLİ NOTLAR:
--   1. Parola alanı gerçek parola veya gerçek hash değildir; kimlik doğrulamada
--      kullanılmaya elverişli olmayan geçici Faz 4 işaretçisidir (Faz 6'da yenilenir).
--   2. Fotoğraf verileri 1x1 piksellik geçerli temsili PNG ikili verileridir (68 byte).
--   3. MockListingDataProvider'da MockVehicleCatalog dışındaki 8 renk/çekiş değeri
--      CHECK kısıtlarıyla uyumlu olacak şekilde katalog değerlerine normalize edilmiştir.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- 1. KULLANICILAR (18 kayıt: 16 User [15 Active, 1 Inactive], 2 Admin [2 Active])
-- =============================================================================
INSERT INTO users (user_id, first_name, last_name, email, phone, password_hash, role, status, created_at, updated_at) VALUES
    -- Mevcut InMemoryUserStore sentetik kullanıcıları (7 kayıt)
    (1,   'Örnek',   'Kullanıcı', 'kullanici@example.com',       '0500 000 99 00', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2023-01-15T09:00:00Z', NULL),
    (2,   'Selin',   'Demir',     'selin.demir@example.com',     '0500 000 10 02', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2021-09-08T10:00:00Z', NULL),
    (10,  'Kerem',   'Aydın',     'kerem.aydin@example.com',     '0500 000 10 10', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2024-03-22T11:00:00Z', NULL),
    (11,  'Zeynep',  'Karahan',   'zeynep.karahan@example.com',  '0500 000 10 11', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2025-06-14T12:00:00Z', NULL),
    (12,  'Burak',   'Çelik',     'burak.celik@example.com',     '0500 000 10 12', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2026-02-19T13:00:00Z', NULL),
    (50,  'Elif',    'Şahin',     'elif.sahin@example.com',      '0500 000 10 50', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2026-05-10T14:00:00Z', NULL),
    (100, 'Ahmet',   'Yılmaz',    'admin@example.com',           '0500 000 01 00', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'Admin', 'Active',   '2022-05-01T08:00:00Z', NULL),

    -- Seçenek A: İlan 1007-1016 için karşılıksız OwnerId 13-22 aralığına oluşturulan sentetik kullanıcılar (10 kayıt)
    (13,  'Burak',   'Yıldız',    'burak.yildiz@example.com',    '0500 000 10 07', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2022-01-19T09:00:00Z', NULL),
    (14,  'Elif',    'Öztürk',    'elif.ozturk@example.com',     '0500 000 10 08', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2023-06-04T09:00:00Z', NULL),
    (15,  'Caner',   'Koç',       'caner.koc@example.com',       '0500 000 10 09', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2021-03-14T09:00:00Z', NULL),
    (16,  'Deniz',   'Aksoy',     'deniz.aksoy@example.com',     '0500 000 10 16', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2020-07-29T09:00:00Z', NULL),
    (17,  'Oğuzhan', 'Kurt',      'oguzhan.kurt@example.com',    '0500 000 10 17', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2021-12-01T09:00:00Z', NULL),
    (18,  'Merve',   'Yalçın',    'merve.yalcin@example.com',    '0500 000 10 18', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2023-01-10T09:00:00Z', NULL),
    (19,  'Serkan',  'Doğan',     'serkan.dogan@example.com',    '0500 000 10 19', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2020-04-05T09:00:00Z', NULL),
    (20,  'Buse',    'Karaca',    'buse.karaca@example.com',     '0500 000 10 20', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2024-03-18T09:00:00Z', NULL),
    -- Sentetik test senaryosu: Pasif kullanıcıya ait Active ilan (İlan #1015) testi için status = Inactive
    (21,  'Tolga',   'Polat',     'tolga.polat@example.com',     '0500 000 10 21', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Inactive', '2022-08-22T09:00:00Z', '2026-12-01T10:00:00Z'),
    (22,  'Kaan',    'Yılmaz',    'kaan.yilmaz@example.com',     '0500 000 10 22', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'User',  'Active',   '2019-11-30T09:00:00Z', NULL),

    -- En az iki aktif yönetici gereksinimi için ikinci sentetik yönetici (1 kayıt)
    (101, 'Ayşe',    'Kaya',      'ayse.kaya.admin@example.com', '0500 000 01 01', '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!', 'Admin', 'Active',   '2023-04-10T08:30:00Z', NULL);

-- =============================================================================
-- 2. MARKALAR (12 kayıt — MockVehicleCatalog.cs)
-- =============================================================================
INSERT INTO brands (brand_id, name, is_active, created_at) VALUES
    (1,  'Audi',          TRUE, '2024-01-10T09:00:00Z'),
    (2,  'BMW',           TRUE, '2024-01-11T09:00:00Z'),
    (3,  'Fiat',          TRUE, '2024-01-12T09:00:00Z'),
    (4,  'Ford',          TRUE, '2024-01-13T09:00:00Z'),
    (5,  'Honda',         TRUE, '2024-01-14T09:00:00Z'),
    (6,  'Hyundai',       TRUE, '2024-01-15T09:00:00Z'),
    (7,  'Mercedes-Benz', TRUE, '2024-01-16T09:00:00Z'),
    (8,  'Opel',          TRUE, '2024-01-17T09:00:00Z'),
    (9,  'Peugeot',       TRUE, '2024-01-18T09:00:00Z'),
    (10, 'Renault',       TRUE, '2024-01-19T09:00:00Z'),
    (11, 'Toyota',        TRUE, '2024-01-20T09:00:00Z'),
    (12, 'Volkswagen',    TRUE, '2024-01-21T09:00:00Z');

-- =============================================================================
-- 3. TAŞIT KATEGORİLERİ (1 kayıt — MockVehicleCatalog.Categories)
-- =============================================================================
INSERT INTO vehicle_categories (category_id, name, is_active) VALUES
    (1, 'Otomobil', TRUE);

-- =============================================================================
-- 4. ŞEHİRLER (7 kayıt — MockVehicleCatalog.CityDistrictsMap)
-- =============================================================================
INSERT INTO cities (city_id, name, plate_code) VALUES
    (1, 'Ankara',    '06'),
    (2, 'Antalya',   '07'),
    (3, 'Bursa',     '16'),
    (4, 'Eskişehir', '26'),
    (5, 'İstanbul',  '34'),
    (6, 'İzmir',     '35'),
    (7, 'Konya',     '42');

-- =============================================================================
-- 5. TAŞIT MODELLERİ (48 kayıt — 12 marka x 4 model)
-- =============================================================================
INSERT INTO vehicle_models (model_id, brand_id, name, is_active, created_at) VALUES
    -- Audi (1)
    (1,  1,  'A3',       TRUE, '2024-01-11T09:00:00Z'),
    (2,  1,  'A4',       TRUE, '2024-01-12T09:00:00Z'),
    (3,  1,  'A6',       TRUE, '2024-01-13T09:00:00Z'),
    (4,  1,  'Q3',       TRUE, '2024-01-14T09:00:00Z'),
    -- BMW (2)
    (5,  2,  '118i',     TRUE, '2024-01-12T09:00:00Z'),
    (6,  2,  '320i',     TRUE, '2024-01-13T09:00:00Z'),
    (7,  2,  '520i',     TRUE, '2024-01-14T09:00:00Z'),
    (8,  2,  'X1',       TRUE, '2024-01-15T09:00:00Z'),
    -- Fiat (3)
    (9,  3,  '500',      TRUE, '2024-01-13T09:00:00Z'),
    (10, 3,  'Egea',     TRUE, '2024-01-14T09:00:00Z'),
    (11, 3,  'Linea',    TRUE, '2024-01-15T09:00:00Z'),
    (12, 3,  'Tipo',     TRUE, '2024-01-16T09:00:00Z'),
    -- Ford (4)
    (13, 4,  'Fiesta',   TRUE, '2024-01-14T09:00:00Z'),
    (14, 4,  'Focus',    TRUE, '2024-01-15T09:00:00Z'),
    (15, 4,  'Kuga',     TRUE, '2024-01-16T09:00:00Z'),
    (16, 4,  'Puma',     TRUE, '2024-01-17T09:00:00Z'),
    -- Honda (5)
    (17, 5,  'Civic',    TRUE, '2024-01-15T09:00:00Z'),
    (18, 5,  'CR-V',     TRUE, '2024-01-16T09:00:00Z'),
    (19, 5,  'HR-V',     TRUE, '2024-01-17T09:00:00Z'),
    (20, 5,  'Jazz',     TRUE, '2024-01-18T09:00:00Z'),
    -- Hyundai (6)
    (21, 6,  'Elantra',  TRUE, '2024-01-16T09:00:00Z'),
    (22, 6,  'i20',      TRUE, '2024-01-17T09:00:00Z'),
    (23, 6,  'i30',      TRUE, '2024-01-18T09:00:00Z'),
    (24, 6,  'Tucson',   TRUE, '2024-01-19T09:00:00Z'),
    -- Mercedes-Benz (7)
    (25, 7,  'A180',     TRUE, '2024-01-17T09:00:00Z'),
    (26, 7,  'C200',     TRUE, '2024-01-18T09:00:00Z'),
    (27, 7,  'E200',     TRUE, '2024-01-19T09:00:00Z'),
    (28, 7,  'GLA 200',  TRUE, '2024-01-20T09:00:00Z'),
    -- Opel (8)
    (29, 8,  'Astra',    TRUE, '2024-01-18T09:00:00Z'),
    (30, 8,  'Corsa',    TRUE, '2024-01-19T09:00:00Z'),
    (31, 8,  'Insignia', TRUE, '2024-01-20T09:00:00Z'),
    (32, 8,  'Mokka',    TRUE, '2024-01-21T09:00:00Z'),
    -- Peugeot (9)
    (33, 9,  '2008',     TRUE, '2024-01-19T09:00:00Z'),
    (34, 9,  '208',      TRUE, '2024-01-20T09:00:00Z'),
    (35, 9,  '3008',     TRUE, '2024-01-21T09:00:00Z'),
    (36, 9,  '308',      TRUE, '2024-01-22T09:00:00Z'),
    -- Renault (10)
    (37, 10, 'Austral',  TRUE, '2024-01-20T09:00:00Z'),
    (38, 10, 'Clio',     TRUE, '2024-01-21T09:00:00Z'),
    (39, 10, 'Megane',   TRUE, '2024-01-22T09:00:00Z'),
    (40, 10, 'Taliant',  TRUE, '2024-01-23T09:00:00Z'),
    -- Toyota (11)
    (41, 11, 'C-HR',     TRUE, '2024-01-21T09:00:00Z'),
    (42, 11, 'Corolla',  TRUE, '2024-01-22T09:00:00Z'),
    (43, 11, 'RAV4',     TRUE, '2024-01-23T09:00:00Z'),
    (44, 11, 'Yaris',    TRUE, '2024-01-24T09:00:00Z'),
    -- Volkswagen (12)
    (45, 12, 'Golf',     TRUE, '2024-01-22T09:00:00Z'),
    (46, 12, 'Passat',   TRUE, '2024-01-23T09:00:00Z'),
    (47, 12, 'Polo',     TRUE, '2024-01-24T09:00:00Z'),
    (48, 12, 'T-Roc',    TRUE, '2024-01-25T09:00:00Z');

-- =============================================================================
-- 6. İLÇELER (26 kayıt — MockVehicleCatalog.CityDistrictsMap)
-- =============================================================================
INSERT INTO districts (district_id, city_id, name) VALUES
    -- Ankara (1)
    (1,  1, 'Çankaya'),
    (2,  1, 'Etimesgut'),
    (3,  1, 'Keçiören'),
    (4,  1, 'Mamak'),
    (5,  1, 'Yenimahalle'),
    -- Antalya (2)
    (6,  2, 'Alanya'),
    (7,  2, 'Kepez'),
    (8,  2, 'Konyaaltı'),
    (9,  2, 'Muratpaşa'),
    -- Bursa (3)
    (10, 3, 'Nilüfer'),
    (11, 3, 'Osmangazi'),
    (12, 3, 'Yıldırım'),
    -- Eskişehir (4)
    (13, 4, 'Odunpazarı'),
    (14, 4, 'Tepebaşı'),
    -- İstanbul (5)
    (15, 5, 'Ataşehir'),
    (16, 5, 'Beşiktaş'),
    (17, 5, 'Kadıköy'),
    (18, 5, 'Sarıyer'),
    (19, 5, 'Üsküdar'),
    -- İzmir (6)
    (20, 6, 'Bornova'),
    (21, 6, 'Buca'),
    (22, 6, 'Karşıyaka'),
    (23, 6, 'Konak'),
    -- Konya (7)
    (24, 7, 'Karatay'),
    (25, 7, 'Meram'),
    (26, 7, 'Selçuklu');

-- =============================================================================
-- 7. TAŞITLAR (18 kayıt — MockListingDataProvider 18 ilanı ile 1:1 eşleşir)
-- =============================================================================
INSERT INTO vehicles (
    vehicle_id, model_id, category_id, trim_level, model_year, mileage,
    fuel_type, transmission, body_type, color, vehicle_condition,
    engine_displacement_cc, engine_power_hp, drive_type, has_heavy_damage_record,
    created_at
) VALUES
    (1001, 45, 1, '1.5 TSI Life',              2021, 65000, 'Benzin',       'Otomatik',      'Hatchback', 'Beyaz',  'İkinci El', 1498, 130, 'Önden Çekiş',           FALSE, '2026-12-13T10:00:00Z'),
    (1002, 39, 1, '1.5 Blue dCi Touch',        2020, 82000, 'Dizel',        'Otomatik',      'Sedan',     'Gri',    'İkinci El', 1461, 115, 'Önden Çekiş',           FALSE, '2026-12-11T10:00:00Z'),
    (1003, 42, 1, '1.8 Hybrid Dream',          2023, 32000, 'Hibrit',       'Otomatik',      'Sedan',     'Gümüş',  'İkinci El', 1798, 140, 'Önden Çekiş',           FALSE, '2026-12-14T08:00:00Z'),
    (1004, 10, 1, '1.4 Fire Urban',            2022, 58000, 'LPG & Benzin', 'Manuel',        'Sedan',     'Beyaz',  'İkinci El', 1368,  95, 'Önden Çekiş',           FALSE, '2026-12-09T10:00:00Z'),
    (1005,  6, 1, 'M Sport',                   2022, 42000, 'Benzin',       'Otomatik',      'Sedan',     'Mavi',   'İkinci El', 1597, 170, 'Arkadan İtiş',          FALSE, '2026-12-12T10:00:00Z'),
    (1006, 14, 1, '1.5 EcoBlue Titanium',      2021, 75000, 'Dizel',        'Otomatik',      'Hatchback', 'Siyah',  'İkinci El', 1499, 120, 'Önden Çekiş',           FALSE, '2026-12-07T10:00:00Z'),
    (1007, 17, 1, '1.5 VTEC Turbo Executive+', 2022, 48000, 'Benzin',       'Otomatik',      'Sedan',     'Kırmızı','İkinci El', 1498, 182, 'Önden Çekiş',           FALSE, '2026-12-10T10:00:00Z'),
    (1008, 22, 1, '1.4 MPI Style',             2023, 26000, 'Benzin',       'Otomatik',      'Hatchback', 'Mavi',   'İkinci El', 1368, 100, 'Önden Çekiş',           FALSE, '2026-12-12T11:00:00Z'),
    (1009, 35, 1, '1.5 BlueHDi Allure',        2021, 71000, 'Dizel',        'Otomatik',      'SUV',       'Gri',    'İkinci El', 1499, 130, 'Önden Çekiş',           FALSE, '2026-12-08T10:00:00Z'),
    (1010, 26, 1, '4MATIC AMG',                2022, 45000, 'Benzin',       'Otomatik',      'Sedan',     'Siyah',  'İkinci El', 1496, 204, 'Dört Tekerlekten Çekiş',FALSE, '2026-12-13T11:00:00Z'),
    (1011, 29, 1, '1.2 Turbo GS Line',         2020, 95000, 'Benzin',       'Manuel',        'Hatchback', 'Beyaz',  'İkinci El', 1199, 130, 'Önden Çekiş',           FALSE, '2026-12-04T10:00:00Z'),
    (1012,  1, 1, '35 TFSI S-Line',            2023, 28000, 'Benzin',       'Yarı Otomatik', 'Sedan',     'Gri',    'İkinci El', 1498, 150, 'Önden Çekiş',           FALSE, '2026-12-11T11:00:00Z'),
    (1013, 46, 1, '1.5 TSI Business',          2022, 54000, 'Benzin',       'Yarı Otomatik', 'Sedan',     'Mavi',   'İkinci El', 1498, 150, 'Önden Çekiş',           FALSE, '2026-12-06T10:00:00Z'),
    (1014, 38, 1, '1.0 TCe Touch',             2023, 19500, 'Benzin',       'Otomatik',      'Hatchback', 'Diğer',  'İkinci El',  999,  90, 'Önden Çekiş',           FALSE, '2026-12-10T11:00:00Z'),
    (1015, 41, 1, '1.8 Hybrid Flame',          2021, 61000, 'Hibrit',       'Otomatik',      'SUV',       'Beyaz',  'İkinci El', 1798, 122, 'Önden Çekiş',           FALSE, '2026-12-05T10:00:00Z'),
    (1016,  7, 1, 'Special Edition',           2021, 68000, 'Benzin',       'Otomatik',      'Sedan',     'Gri',    'İkinci El', 1597, 170, 'Arkadan İtiş',          NULL,  '2026-12-02T10:00:00Z'),
    (1051, 13, 1, '1.0 EcoBoost Style',        2020, 64000, 'Benzin',       'Otomatik',      'Hatchback', 'Mavi',   'İkinci El',  998, 100, 'Önden Çekiş',           FALSE, '2026-11-30T10:00:00Z'),
    (1052, 30, 1, '1.2 Edition',               2021, 49000, 'Benzin',       'Otomatik',      'Hatchback', 'Beyaz',  'İkinci El', 1199, 100, 'Önden Çekiş',           FALSE, '2026-11-23T10:00:00Z');

-- =============================================================================
-- 8. İLANLAR (18 kayıt — 5 hedef test durumunun tamamını kapsar)
--   - Active + Unrestricted + Active Owner: 1001..1010, 1012..1014, 1016 (14 ilan)
--   - Active + Restricted (sentetik test):  1011 (1 ilan)
--   - Active + Unrestricted + Inactive Owner (sentetik test): 1015 (1 ilan, owner=21)
--   - Inactive + Unrestricted: 1051 (1 ilan)
--   - Sold + Unrestricted (sentetik sold_at): 1052 (1 ilan)
-- =============================================================================
INSERT INTO listings (
    listing_id, owner_id, vehicle_id, district_id, title, description, price,
    status, moderation_status, is_exchange_available, has_warranty,
    created_at, updated_at, sold_at
) VALUES
    (1001, 1,  1001,  1, 'Hatasıza Yakın Bakımlı Volkswagen Golf 1.5 TSI',
     'Araç düzenli olarak yetkili serviste bakıma girmiştir. İç mekânında sigara içilmemiş, döşemeleri temiz korunmuştur. Yedek anahtarı ve bakım kitapçıkları mevcuttur. Şehir içi ve uzun yol kullanımı son derece konforludur.',
     1150000.00, 'Active',   'Unrestricted', FALSE, FALSE, '2026-12-13T10:00:00Z', NULL, NULL),

    (1002, 2,  1002, 17, 'İlk Sahibinden Temiz Renault Megane 1.5 Blue dCi',
     'İlk sahibinden düzenli kullanılmış, yakıt tüketimi oldukça ekonomik bir sedan araçtır. Tüm periyodik bakımları zamanında yapılmıştır. Lastikler yeni durumdadır ve muayenesi günceldir.',
     925000.00,  'Active',   'Unrestricted', TRUE,  FALSE, '2026-12-11T10:00:00Z', NULL, NULL),

    (1003, 1,  1003, 20, 'Düşük Kilometreli Toyota Corolla 1.8 Hybrid Dream',
     'Düşük kilometreli hibrit motorlu Toyota Corolla. Şehir içi sürüşlerde sessiz ve düşük tüketimli performans sunar. Hibrit batarya kontrolleri ve periyodik bakımları yetkili serviste tamamlanmıştır.',
     1280000.00, 'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-14T08:00:00Z', NULL, NULL),

    (1004, 10, 1004, 10, 'Ekonomik Aile Aracı Fiat Egea 1.4 Fire Urban',
     'Geniş bagaj hacmi ve uygun bakım maliyetleriyle öne çıkan ekonomik aile aracıdır. LPG sistemi ruhsata işlidir ve bakımları düzenli olarak yapılmıştır.',
     765000.00,  'Active',   'Unrestricted', TRUE,  NULL,  '2026-12-09T10:00:00Z', NULL, NULL),

    (1005, 11, 1005, 16, 'Yetkili Servis Bakımlı BMW 320i M Sport',
     'Yetkili servis bakımlı, M Sport donanım paketli BMW 320i. Spor koltuklar, dijital gösterge paneli, geri görüş kamerası ve sürüş destek paketleriyle eksiksiz durumdadır. Kapalı garajda muhafaza edilmiştir.',
     2350000.00, 'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-12T10:00:00Z', NULL, NULL),

    (1006, 12, 1006,  5, 'Değişensiz Ford Focus 1.5 EcoBlue Titanium',
     'Değişensiz, uzun yol ağırlıklı kullanılmış Ford Focus Titanium. Yol tutuşu ve konfor donanımlarıyla dengeli bir sürüş deneyimi sunar. Triger ve sıvı bakımları yeni yapılmıştır.',
     980000.00,  'Active',   'Unrestricted', FALSE, FALSE, '2026-12-07T10:00:00Z', '2026-12-09T14:00:00Z', NULL),

    (1007, 13, 1007,  9, 'Sunrooflu Honda Civic 1.5 VTEC Turbo Executive+',
     'Sunroof, deri döşeme, şerit takip ve adaptif hız sabitleyici donanımlarına sahip Executive+ paket Honda Civic. Ekspertize açıktır ve iç-dış kozmetiği çok iyi durumdadır.',
     1420000.00, 'Active',   'Unrestricted', TRUE,  TRUE,  '2026-12-10T10:00:00Z', NULL, NULL),

    (1008, 14, 1008, 14, 'Garantisi Devam Eden Hyundai i20 1.4 MPI Style',
     'Üretici garantisi devam eden, şehir içi park ve kullanım kolaylığı sunan düşük kilometreli Hyundai i20. Apple CarPlay ve Android Auto destekli multimedya ekranı bulunmaktadır.',
     890000.00,  'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-12T11:00:00Z', NULL, NULL),

    (1009, 15, 1009, 22, 'Cam Tavanlı Peugeot 3008 1.5 BlueHDi Allure',
     'Panoramik cam tavanlı, geniş iç hacimli Peugeot 3008 Allure. Uzun yolculuklar için yüksek konfor ve düşük yakıt tüketimi sunar. Yedek anahtarı ve servis faturaları mevcuttur.',
     1480000.00, 'Active',   'Unrestricted', TRUE,  FALSE, '2026-12-08T10:00:00Z', NULL, NULL),

    (1010, 16, 1010, 18, 'Özel Sipariş Mercedes-Benz C200 4MATIC AMG',
     'Özel sipariş AMG iç ve dış paketli, 4MATIC dört tekerlekten çekiş sistemine sahip Mercedes-Benz C200. Ambiyans aydınlatma, hafızalı ön koltuklar ve 360 derece kamera sistemi mevcuttur.',
     2650000.00, 'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-13T11:00:00Z', NULL, NULL),

    -- Sentetik test senaryosu: Active + Restricted ilan
    (1011, 17, 1011, 26, 'Temiz Kullanılmış Opel Astra 1.2 Turbo GS Line',
     'Temiz kullanılmış, sportif GS Line tasarım detaylarına sahip Opel Astra. Motor ve yürüyen aksamı sorunsuzdur. Düzenli olarak özel serviste bakımları yapılmıştır.',
     840000.00,  'Active',   'Restricted',   TRUE,  FALSE, '2026-12-04T10:00:00Z', '2026-12-10T15:30:00Z', NULL),

    (1012, 18, 1012,  2, 'S-Line Paket Audi A3 Sedan 35 TFSI',
     'Düşük kilometreli, S-Line spor paketli Audi A3 Sedan. Matrix LED farlar, sanal kokpit ve kablosuz şarj gibi güncel donanımlara sahiptir. Boyasız ve hatasızdır.',
     1950000.00, 'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-11T11:00:00Z', NULL, NULL),

    (1013, 19, 1013,  3, 'Uzun Yol Bakımlı Volkswagen Passat 1.5 TSI Business',
     'Uzun yol ağırlıklı kullanılmış, geniş arka diz mesafesi ve konforlu süspansiyon yapısıyla öne çıkan Volkswagen Passat Business. Tüm bakımları zamanında yapılmıştır.',
     1790000.00, 'Active',   'Unrestricted', FALSE, FALSE, '2026-12-06T10:00:00Z', NULL, NULL),

    (1014, 20, 1014, 11, 'Şehir İçi İdeal Renault Clio 1.0 TCe Touch',
     'Çok düşük kilometreli, şehir içi kullanım için son derece pratik Renault Clio. Garantisi devam etmektedir ve içi ilk günkü temizliğindedir.',
     875000.00,  'Active',   'Unrestricted', FALSE, TRUE,  '2026-12-10T11:00:00Z', NULL, NULL),

    -- Sentetik test senaryosu: Pasif kullanıcıya (user_id=21) ait Active ilan
    (1015, 21, 1015,  8, 'Hibrit SUV Toyota C-HR 1.8 Hybrid Flame',
     'Özgün tasarımı ve düşük yakıt tüketimiyle dikkat çeken hibrit SUV Toyota C-HR. Geri görüş kamerası, çift bölgeli dijital klima ve Toyota Safety Sense güvenlik paketi mevcuttur.',
     1360000.00, 'Active',   'Unrestricted', TRUE,  TRUE,  '2026-12-05T10:00:00Z', NULL, NULL),

    (1016, 22, 1016, 23, 'Executive Paket BMW 520i Special Edition',
     'Üst segment sürüş konforu sunan BMW 520i Special Edition. Vakumlu kapılar, elektrikli bagaj, ısıtmalı ön koltuklar ve yüksek çözünürlüklü bilgi-eğlence ekranı ile donatılmıştır.',
     2890000.00, 'Active',   'Unrestricted', FALSE, NULL,  '2026-12-02T10:00:00Z', NULL, NULL),

    (1051, 1,  1051,  1, 'Geçici Yayından Kaldırılmış Ford Fiesta 1.0 EcoBoost',
     'Kullanıcı yönetim ekranında Pasif ilan durumunu göstermek için oluşturulmuş sentetik önizleme ilanıdır.',
     795000.00,  'Inactive', 'Unrestricted', FALSE, FALSE, '2026-11-30T10:00:00Z', '2026-12-02T09:00:00Z', NULL),

    -- Sentetik satış tarihi (sold_at) oluşturulma tarihinden sonra olacak şekilde atanmıştır
    (1052, 1,  1052, 20, 'Bakımlı Şehir İçi Opel Corsa 1.2 Edition',
     'Kullanıcı yönetim ekranında Satıldı durumunu göstermek için oluşturulmuş sentetik önizleme ilanıdır.',
     860000.00,  'Sold',     'Unrestricted', FALSE, FALSE, '2026-11-23T10:00:00Z', '2026-12-05T16:00:00Z', '2026-12-05T16:00:00Z');

-- =============================================================================
-- 9. FAVORİLER (7 kayıt — InMemoryFavoriteStore.cs ile birebir)
-- =============================================================================
INSERT INTO favorites (user_id, listing_id, created_at) VALUES
    (1, 1001, '2026-12-12T10:00:00Z'),
    (1, 1005, '2026-12-13T10:00:00Z'),
    (1, 1007, '2026-12-14T06:00:00Z'),
    (1, 1051, '2026-12-09T10:00:00Z'),
    (1, 1052, '2026-12-06T10:00:00Z'),
    (2, 1001, '2026-12-11T10:00:00Z'),
    (2, 1004, '2026-12-10T10:00:00Z');

-- =============================================================================
-- 10. İLAN FOTOĞRAFLARI (19 kayıt: 18 kapak fotoğrafı + #1001 için 2. galeri fotoğrafı)
-- Temsili veri: 1x1 piksellik geçerli PNG (68 byte), Base64'ten BYTEA'ya çözümlenir.
-- =============================================================================
INSERT INTO listing_images (image_id, listing_id, image_data, file_name, mime_type, display_order, created_at) VALUES
    (1,  1001, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1001_cover_sample.png', 'image/png', 1, '2026-12-13T10:00:00Z'),
    (2,  1001, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==', 'base64'), 'listing_1001_front_sample.png', 'image/png', 2, '2026-12-13T10:01:00Z'),
    (3,  1002, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1002_cover_sample.png', 'image/png', 1, '2026-12-11T10:00:00Z'),
    (4,  1003, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1003_cover_sample.png', 'image/png', 1, '2026-12-14T08:00:00Z'),
    (5,  1004, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1004_cover_sample.png', 'image/png', 1, '2026-12-09T10:00:00Z'),
    (6,  1005, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1005_cover_sample.png', 'image/png', 1, '2026-12-12T10:00:00Z'),
    (7,  1006, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1006_cover_sample.png', 'image/png', 1, '2026-12-07T10:00:00Z'),
    (8,  1007, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1007_cover_sample.png', 'image/png', 1, '2026-12-10T10:00:00Z'),
    (9,  1008, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1008_cover_sample.png', 'image/png', 1, '2026-12-12T11:00:00Z'),
    (10, 1009, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1009_cover_sample.png', 'image/png', 1, '2026-12-08T10:00:00Z'),
    (11, 1010, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1010_cover_sample.png', 'image/png', 1, '2026-12-13T11:00:00Z'),
    (12, 1011, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1011_cover_sample.png', 'image/png', 1, '2026-12-04T10:00:00Z'),
    (13, 1012, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1012_cover_sample.png', 'image/png', 1, '2026-12-11T11:00:00Z'),
    (14, 1013, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1013_cover_sample.png', 'image/png', 1, '2026-12-06T10:00:00Z'),
    (15, 1014, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1014_cover_sample.png', 'image/png', 1, '2026-12-10T11:00:00Z'),
    (16, 1015, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1015_cover_sample.png', 'image/png', 1, '2026-12-05T10:00:00Z'),
    (17, 1016, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1016_cover_sample.png', 'image/png', 1, '2026-12-02T10:00:00Z'),
    (18, 1051, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1051_cover_sample.png', 'image/png', 1, '2026-11-30T10:00:00Z'),
    (19, 1052, decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64'), 'listing_1052_cover_sample.png', 'image/png', 1, '2026-11-23T10:00:00Z');

-- =============================================================================
-- 11. MODERASYON GEÇMİŞİ (3 kayıt — listings.moderation_status ile %100 tutarlı)
--   - İlan #1011: Restrict (Admin #100) -> güncel durum: Restricted
--   - İlan #1006: Restrict -> RemoveRestriction (Admin #101) -> güncel durum: Unrestricted
-- =============================================================================
INSERT INTO moderation_history (moderation_id, listing_id, admin_id, action_type, reason, note, created_at) VALUES
    (1, 1006, 101, 'Restrict',          'Yanıltıcı ilan bilgisi',         'Sentetik test: kilometre bilgisinin teyit edilmesi istendi.',      '2026-12-08T09:00:00Z'),
    (2, 1006, 101, 'RemoveRestriction', NULL,                              'Sentetik test: satıcı bilgileri güncellediği için kısıtlama kalktı.', '2026-12-09T14:00:00Z'),
    (3, 1011, 100, 'Restrict',          'Hatalı fiyat veya araç bilgisi',  'Sentetik test: motor ve donanım bilgisinin düzeltilmesi gerekiyor.',  '2026-12-10T15:30:00Z');

-- =============================================================================
-- 12. IDENTITY SEQUENCE SENKRONİZASYONU (10 kimlik tablosu)
-- =============================================================================
SELECT setval(pg_get_serial_sequence('public.users',              'user_id'),       COALESCE((SELECT MAX(user_id)       FROM public.users),              1), true);
SELECT setval(pg_get_serial_sequence('public.brands',             'brand_id'),      COALESCE((SELECT MAX(brand_id)      FROM public.brands),             1), true);
SELECT setval(pg_get_serial_sequence('public.vehicle_models',     'model_id'),      COALESCE((SELECT MAX(model_id)      FROM public.vehicle_models),     1), true);
SELECT setval(pg_get_serial_sequence('public.vehicle_categories', 'category_id'),   COALESCE((SELECT MAX(category_id)   FROM public.vehicle_categories), 1), true);
SELECT setval(pg_get_serial_sequence('public.vehicles',           'vehicle_id'),    COALESCE((SELECT MAX(vehicle_id)    FROM public.vehicles),           1), true);
SELECT setval(pg_get_serial_sequence('public.cities',             'city_id'),       COALESCE((SELECT MAX(city_id)       FROM public.cities),             1), true);
SELECT setval(pg_get_serial_sequence('public.districts',          'district_id'),   COALESCE((SELECT MAX(district_id)   FROM public.districts),          1), true);
SELECT setval(pg_get_serial_sequence('public.listings',           'listing_id'),    COALESCE((SELECT MAX(listing_id)    FROM public.listings),           1), true);
SELECT setval(pg_get_serial_sequence('public.listing_images',     'image_id'),      COALESCE((SELECT MAX(image_id)      FROM public.listing_images),     1), true);
SELECT setval(pg_get_serial_sequence('public.moderation_history', 'moderation_id'), COALESCE((SELECT MAX(moderation_id) FROM public.moderation_history), 1), true);

COMMIT;
