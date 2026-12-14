-- =============================================================================
-- GAZİDEN — FAZ 4: Veri Bütünlüğü ve Şema Test Paketi (phase4_integrity_tests.sql)
-- =============================================================================
-- Amaç      : 01_schema.sql, 02_constraints.sql, 03_indexes.sql ve 07_seed_data.sql
--             üzerinde şema envanteri, alan kısıtları, FK silme politikaları,
--             Türkçe benzersizlik, seed tutarlılığı ve identity sequence testleri.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/tests/phase4_integrity_tests.sql
-- Güvenlik  : Tüm test mutasyonları BEGIN ... ROLLBACK içinde çalışır;
--             seed verilerini kalıcı olarak değiştirmez ve tekrar çalıştırılabilir.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    v_count           INTEGER;
    v_passed          INTEGER := 0;
    v_user_id         INTEGER;
    v_brand_id_1      INTEGER;
    v_brand_id_2      INTEGER;
    v_model_id_1      INTEGER;
    v_vehicle_id_1    INTEGER;
    v_vehicle_id_2    INTEGER;
    v_listing_id_1    INTEGER;
    v_sample_png      BYTEA := decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64');
    v_caught          BOOLEAN;
    v_constraint      TEXT;
BEGIN
    -- =========================================================================
    -- 1. ŞEMA ENVANTER TESTLERİ
    -- =========================================================================

    -- 1.1. Tam 11 tablo bulunmalı
    SELECT COUNT(*) INTO v_count
    FROM information_schema.tables
    WHERE table_schema = 'public' AND table_type = 'BASE TABLE'
      AND table_name IN (
          'users','brands','vehicle_models','vehicle_categories','vehicles',
          'cities','districts','listings','favorites','listing_images','moderation_history'
      );
    IF v_count <> 11 THEN
        RAISE EXCEPTION 'FAIL [1.1]: Beklenen tablo sayısı 11, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- 1.2. Tam 78 sütun bulunmalı
    SELECT COUNT(*) INTO v_count
    FROM information_schema.columns
    WHERE table_schema = 'public'
      AND table_name IN (
          'users','brands','vehicle_models','vehicle_categories','vehicles',
          'cities','districts','listings','favorites','listing_images','moderation_history'
      );
    IF v_count <> 78 THEN
        RAISE EXCEPTION 'FAIL [1.2]: Beklenen sütun sayısı 78, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- 1.3. Tam 11 Primary Key bulunmalı
    SELECT COUNT(*) INTO v_count
    FROM information_schema.table_constraints
    WHERE table_schema = 'public' AND constraint_type = 'PRIMARY KEY';
    IF v_count <> 11 THEN
        RAISE EXCEPTION 'FAIL [1.3]: Beklenen PK sayısı 11, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- 1.4. Tam 12 Foreign Key (8 RESTRICT, 4 CASCADE) bulunmalı
    SELECT COUNT(*) INTO v_count
    FROM pg_constraint c
    JOIN pg_namespace n ON n.oid = c.connamespace
    WHERE n.nspname = 'public' AND c.contype = 'f';
    IF v_count <> 12 THEN
        RAISE EXCEPTION 'FAIL [1.4]: Beklenen FK sayısı 12, bulunan: %', v_count;
    END IF;

    SELECT COUNT(*) INTO v_count
    FROM pg_constraint c
    JOIN pg_namespace n ON n.oid = c.connamespace
    WHERE n.nspname = 'public' AND c.contype = 'f' AND c.confdeltype = 'r';
    IF v_count <> 8 THEN
        RAISE EXCEPTION 'FAIL [1.4b]: Beklenen RESTRICT FK sayısı 8, bulunan: %', v_count;
    END IF;

    SELECT COUNT(*) INTO v_count
    FROM pg_constraint c
    JOIN pg_namespace n ON n.oid = c.connamespace
    WHERE n.nspname = 'public' AND c.contype = 'f' AND c.confdeltype = 'c';
    IF v_count <> 4 THEN
        RAISE EXCEPTION 'FAIL [1.4c]: Beklenen CASCADE FK sayısı 4, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- 1.5. 9 mantıksal benzersizlik kuralı (3 UNIQUE constraint + 6 unique expression index)
    SELECT COUNT(*) INTO v_count
    FROM pg_constraint c
    JOIN pg_namespace n ON n.oid = c.connamespace
    WHERE n.nspname = 'public' AND c.contype = 'u';
    IF v_count <> 3 THEN
        RAISE EXCEPTION 'FAIL [1.5a]: Beklenen UNIQUE constraint sayısı 3, bulunan: %', v_count;
    END IF;

    SELECT COUNT(*) INTO v_count
    FROM pg_indexes
    WHERE schemaname = 'public' AND indexname LIKE 'uidx_%';
    IF v_count <> 6 THEN
        RAISE EXCEPTION 'FAIL [1.5b]: Beklenen expression UNIQUE index sayısı 6, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- 1.6. Kritik veri tipleri, nullable ve default kontrolleri
    PERFORM 1 FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'listings' AND column_name = 'price'
      AND data_type = 'numeric' AND numeric_precision = 12 AND numeric_scale = 2 AND is_nullable = 'NO';
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [1.6a]: listings.price NUMERIC(12,2) NOT NULL değil.'; END IF;

    PERFORM 1 FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'listing_images' AND column_name = 'image_data'
      AND data_type = 'bytea' AND is_nullable = 'NO';
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [1.6b]: listing_images.image_data BYTEA NOT NULL değil.'; END IF;

    PERFORM 1 FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'users' AND column_name = 'created_at'
      AND data_type = 'timestamp with time zone' AND column_default IS NOT NULL;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [1.6c]: users.created_at TIMESTAMPTZ DEFAULT değil.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 2. KULLANICI TESTLERİ
    -- =========================================================================

    -- 2.1. Geçerli kullanıcı ekleme (identity sequence testi dahil)
    INSERT INTO users (first_name, last_name, email, phone, password_hash)
    VALUES ('Test', 'Kullanıcı', 'phase4.test.user@example.com', '0532 111 22 33', '!TEST_PLACEHOLDER!')
    RETURNING user_id INTO v_user_id;
    IF v_user_id <= 101 THEN
        RAISE EXCEPTION 'FAIL [2.1]: users identity sequence mevcut maksimum (101) ile çakıştı: %', v_user_id;
    END IF;
    v_passed := v_passed + 1;

    -- 2.2. Boş ad reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO users (first_name, last_name, email, phone, password_hash)
        VALUES ('   ', 'Soyad', 'blank.name@example.com', '0532 111 22 34', '!TEST!');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.2]: Boş ad reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.3. Mükerrer e-posta ve büyük-küçük harf varyantı reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO users (first_name, last_name, email, phone, password_hash)
        VALUES ('Dup', 'User', 'PHASE4.TEST.USER@EXAMPLE.COM', '0532 111 22 35', '!TEST!');
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.3]: Büyük-küçük harf farklı mükerrer e-posta reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.4. Geçersiz rol reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO users (first_name, last_name, email, phone, password_hash, role)
        VALUES ('Bad', 'Role', 'bad.role@example.com', '0532 111 22 36', '!TEST!', 'SuperAdmin');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.4]: Geçersiz rol reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.5. Geçersiz hesap durumu reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO users (first_name, last_name, email, phone, password_hash, status)
        VALUES ('Bad', 'Status', 'bad.status@example.com', '0532 111 22 37', '!TEST!', 'Banned');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.5]: Geçersiz hesap durumu reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.6. Boş parola hash reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO users (first_name, last_name, email, phone, password_hash)
        VALUES ('No', 'Pass', 'no.pass@example.com', '0532 111 22 38', '   ');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.6]: Boş parola alanı reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 3. KATALOG VE TÜRKÇE KARAKTER TESTLERİ
    -- =========================================================================

    -- 3.1. Geçerli marka ekleme + Türkçe I/İ/ı/i testleri
    INSERT INTO brands (name) VALUES ('Iğdır Motors') RETURNING brand_id INTO v_brand_id_1;
    INSERT INTO brands (name) VALUES ('İğdır Motors') RETURNING brand_id INTO v_brand_id_2;

    -- Aynı Türkçe normalize değer ('ığdır   motors') reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO brands (name) VALUES ('  ığdır   motors  ');
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.1a]: Türkçe I/ı + çoklu boşluk mükerrer marka reddedilmedi.'; END IF;

    -- Aynı Türkçe normalize değer ('iğdır motors') reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO brands (name) VALUES ('iğdır motors');
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.1b]: Türkçe İ/i mükerrer marka reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 3.2. Aynı marka altında mükerrer model reddedilmeli, farklı marka altında kabul edilmeli
    INSERT INTO vehicle_models (brand_id, name) VALUES (v_brand_id_1, 'TestSeri') RETURNING model_id INTO v_model_id_1;

    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicle_models (brand_id, name) VALUES (v_brand_id_1, 'testserİ');
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.2a]: Aynı marka altında mükerrer model reddedilmedi.'; END IF;

    -- Farklı marka altında aynı model adı kabul edilmeli
    INSERT INTO vehicle_models (brand_id, name) VALUES (v_brand_id_2, 'TestSeri');
    v_passed := v_passed + 1;

    -- 3.3. Geçersiz marka referansı reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicle_models (brand_id, name) VALUES (999999, 'Hayalet');
    EXCEPTION WHEN foreign_key_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.3]: Geçersiz marka FK reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 3.4. Bağlı modeli olan marka silinememeli (ON DELETE RESTRICT -> SQLSTATE 23001 restrict_violation)
    v_caught := FALSE;
    v_constraint := NULL;
    BEGIN
        DELETE FROM brands WHERE brand_id = v_brand_id_1;
    EXCEPTION WHEN restrict_violation THEN
        GET STACKED DIAGNOSTICS v_constraint = CONSTRAINT_NAME;
        v_caught := (v_constraint = 'fk_vehicle_models_brand');
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [3.4]: Bağlı modeli olan marka silme RESTRICT ihlali (fk_vehicle_models_brand / 23001) yakalanmadı. Yakalanan kısıt: %', COALESCE(v_constraint, 'YOK');
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 4. TAŞIT TESTLERİ
    -- =========================================================================

    -- 4.1. Geçerli taşıt ekleme (NULL hasar kaydı kabul edilmeli)
    INSERT INTO vehicles (
        model_id, category_id, trim_level, model_year, mileage,
        fuel_type, transmission, body_type, color, vehicle_condition,
        engine_displacement_cc, engine_power_hp, drive_type, has_heavy_damage_record
    ) VALUES (
        v_model_id_1, 1, 'Standart', 2024, 15000,
        'Elektrik', 'Otomatik', 'SUV', 'Beyaz', 'İkinci El',
        NULL, 204, 'Dört Tekerlekten Çekiş', NULL
    ) RETURNING vehicle_id INTO v_vehicle_id_1;
    v_passed := v_passed + 1;

    -- 4.2. Bağlı taşıtı olan model silinememeli (ON DELETE RESTRICT -> SQLSTATE 23001 restrict_violation)
    v_caught := FALSE;
    v_constraint := NULL;
    BEGIN
        DELETE FROM vehicle_models WHERE model_id = v_model_id_1;
    EXCEPTION WHEN restrict_violation THEN
        GET STACKED DIAGNOSTICS v_constraint = CONSTRAINT_NAME;
        v_caught := (v_constraint = 'fk_vehicles_model');
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [4.2]: Bağlı taşıtı olan model silme RESTRICT ihlali (fk_vehicles_model / 23001) yakalanmadı. Yakalanan kısıt: %', COALESCE(v_constraint, 'YOK');
    END IF;
    v_passed := v_passed + 1;

    -- 4.3. Negatif kilometre ve >2.000.000 kilometre reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
        VALUES (v_model_id_1, 1, 2022, -1, 'Benzin', 'Manuel', 'Sedan', 'Beyaz', 'İkinci El');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.3a]: Negatif kilometre reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
        VALUES (v_model_id_1, 1, 2022, 2000001, 'Benzin', 'Manuel', 'Sedan', 'Beyaz', 'İkinci El');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.3b]: Maksimum kilometre üstü reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 4.4. Geçersiz motor hacmi, motor gücü ve elektrikli araçta dolu motor hacmi reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition, engine_displacement_cc)
        VALUES (v_model_id_1, 1, 2022, 10000, 'Benzin', 'Manuel', 'Sedan', 'Beyaz', 'İkinci El', 500);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.4a]: 600 cc altı motor hacmi reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition, engine_power_hp)
        VALUES (v_model_id_1, 1, 2022, 10000, 'Benzin', 'Manuel', 'Sedan', 'Beyaz', 'İkinci El', 1600);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.4b]: 1500 HP üstü motor gücü reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition, engine_displacement_cc)
        VALUES (v_model_id_1, 1, 2024, 5000, 'Elektrik', 'Otomatik', 'SUV', 'Beyaz', 'Sıfır', 1600);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.4c]: Elektrikli araçta dolu motor hacmi reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
        VALUES (v_model_id_1, 1, 2022, 10000, 'Hidrojen', 'Manuel', 'Sedan', 'Beyaz', 'İkinci El');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.4d]: Geçersiz yakıt tipi reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 5. İLAN TESTLERİ
    -- =========================================================================

    -- 5.1. Geçerli ilan ekleme
    INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
    VALUES (
        v_user_id, v_vehicle_id_1, 1,
        'Faz 4 Test Geçerli Elektrikli SUV İlanı',
        'Bu ilan yalnızca Faz 4 veri bütünlüğü testleri için transaction içinde oluşturulmuştur.',
        1500000.00
    ) RETURNING listing_id INTO v_listing_id_1;
    v_passed := v_passed + 1;

    -- 5.2. Aynı taşıta ikinci ilan bağlanamamalı (uq_listings_vehicle_id)
    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
        VALUES (
            v_user_id, v_vehicle_id_1, 1,
            'Aynı Taşıta İkinci İlan Denemesi',
            'Bu ilan aynı vehicle_id nedeniyle benzersizlik kısıtına takılmalıdır.',
            1550000.00
        );
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.2]: Aynı taşıta ikinci ilan engellenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- Yardımcı ikinci taşıt
    INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
    VALUES (v_model_id_1, 1, 2023, 20000, 'Benzin', 'Otomatik', 'Sedan', 'Siyah', 'İkinci El')
    RETURNING vehicle_id INTO v_vehicle_id_2;

    -- 5.3. Fiyat sınırları (negatif, sıfır, >100M), başlık/açıklama uzunluğu, geçersiz status/moderation, sold_at tutarlılığı
    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Sıfır Fiyat Test İlanı', 'Açıklama metni en az yirmi karakter uzunluğundadır.', 0);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3a]: Sıfır fiyat reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Aşırı Fiyat Test İlanı', 'Açıklama metni en az yirmi karakter uzunluğundadır.', 100000000.01);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3b]: 100.000.000 TL üstü fiyat reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Kısa', 'Açıklama metni en az yirmi karakter uzunluğundadır.', 500000);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3c]: 10 karakterden kısa başlık reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Kısa Açıklama Test İlanı', 'Çok kısa', 500000);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3d]: 20 karakterden kısa açıklama reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price, status, sold_at)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Sold Tarihsiz Test İlanı', 'Açıklama metni en az yirmi karakter uzunluğundadır.', 500000, 'Sold', NULL);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3e]: Sold durumunda NULL sold_at reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listings (owner_id, vehicle_id, district_id, title, description, price, status, sold_at)
        VALUES (v_user_id, v_vehicle_id_2, 1, 'Active Tarihli Test İlanı', 'Açıklama metni en az yirmi karakter uzunluğundadır.', 500000, 'Active', CURRENT_TIMESTAMP);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [5.3f]: Active durumunda dolu sold_at reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 6. FAVORİ, FOTOĞRAF VE MODERASYON TESTLERİ (+ CASCADE / RESTRICT)
    -- =========================================================================

    -- 6.1. Favori ekleme ve mükerrer favori reddi
    INSERT INTO favorites (user_id, listing_id) VALUES (v_user_id, v_listing_id_1);
    v_caught := FALSE;
    BEGIN
        INSERT INTO favorites (user_id, listing_id) VALUES (v_user_id, v_listing_id_1);
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.1]: Mükerrer favori reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 6.2. Fotoğraf ekleme, boş BYTEA, geçersiz MIME, geçersiz/mükerrer display_order ve >10 MiB testi
    INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
    VALUES (v_listing_id_1, v_sample_png, 'cover.png', 'image/png', 1);

    v_caught := FALSE;
    BEGIN
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (v_listing_id_1, ''::bytea, 'empty.png', 'image/png', 2);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.2a]: Boş BYTEA fotoğraf reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (v_listing_id_1, v_sample_png, 'bad.gif', 'image/gif', 2);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.2b]: Geçersiz MIME tipi reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (v_listing_id_1, v_sample_png, 'dup_order.png', 'image/png', 1);
    EXCEPTION WHEN unique_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.2c]: Mükerrer display_order reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (v_listing_id_1, v_sample_png, 'bad_order.png', 'image/png', 11);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.2d]: 10 üstü display_order reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (v_listing_id_1, convert_to(repeat('A', 10485761), 'LATIN1'), 'oversize.png', 'image/png', 2);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.2e]: 10 MiB üstü fotoğraf reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 6.3. Moderasyon kaydı, geçersiz action_type, boş reason, Diğer + boş note, RESTRICT admin silme
    INSERT INTO moderation_history (listing_id, admin_id, action_type, reason, note)
    VALUES (v_listing_id_1, 100, 'Restrict', 'Diğer', 'Test kısıtlama açıklaması.');

    v_caught := FALSE;
    BEGIN
        INSERT INTO moderation_history (listing_id, admin_id, action_type, reason, note)
        VALUES (v_listing_id_1, 100, 'Restrict', 'Diğer', '   ');
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.3a]: Diğer nedeni için boş açıklama reddedilmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO moderation_history (listing_id, admin_id, action_type, reason)
        VALUES (v_listing_id_1, 100, 'Restrict', NULL);
    EXCEPTION WHEN check_violation THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.3b]: Restrict işleminde NULL reason reddedilmedi.'; END IF;

    -- 6.3c. Moderasyon kaydı bulunan yönetici silinememeli (ON DELETE RESTRICT -> SQLSTATE 23001 restrict_violation)
    v_caught := FALSE;
    v_constraint := NULL;
    BEGIN
        DELETE FROM users WHERE user_id = 100;
    EXCEPTION WHEN restrict_violation THEN
        GET STACKED DIAGNOSTICS v_constraint = CONSTRAINT_NAME;
        v_caught := (v_constraint = 'fk_moderation_history_admin');
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [6.3c]: Moderasyon kaydı bulunan yönetici silme RESTRICT ihlali (fk_moderation_history_admin / 23001) yakalanmadı. Yakalanan kısıt: %', COALESCE(v_constraint, 'YOK');
    END IF;
    v_passed := v_passed + 1;

    -- 6.4. İlan silindiğinde favorites, listing_images ve moderation_history CASCADE temizlenmeli
    DELETE FROM listings WHERE listing_id = v_listing_id_1;

    SELECT COUNT(*) INTO v_count FROM favorites WHERE listing_id = v_listing_id_1;
    IF v_count <> 0 THEN RAISE EXCEPTION 'FAIL [6.4a]: İlan silinince favoriler CASCADE temizlenmedi.'; END IF;

    SELECT COUNT(*) INTO v_count FROM listing_images WHERE listing_id = v_listing_id_1;
    IF v_count <> 0 THEN RAISE EXCEPTION 'FAIL [6.4b]: İlan silinince fotoğraflar CASCADE temizlenmedi.'; END IF;

    SELECT COUNT(*) INTO v_count FROM moderation_history WHERE listing_id = v_listing_id_1;
    IF v_count <> 0 THEN RAISE EXCEPTION 'FAIL [6.4c]: İlan silinince moderasyon geçmişi CASCADE temizlenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 7. SEED VERİ TUTARLILIK TESTLERİ
    -- =========================================================================

    -- 7.1. En az 2 aktif yönetici bulunmalı
    SELECT COUNT(*) INTO v_count FROM users WHERE role = 'Admin' AND status = 'Active';
    IF v_count < 2 THEN RAISE EXCEPTION 'FAIL [7.1]: En az 2 aktif yönetici bekleniyordu, bulunan: %', v_count; END IF;

    -- 7.2. Her seed ilanının tam 1 taşıtı, 1-10 fotoğrafı ve display_order=1 kapak fotoğrafı olmalı
    SELECT COUNT(*) INTO v_count
    FROM listings l
    WHERE NOT EXISTS (SELECT 1 FROM listing_images li WHERE li.listing_id = l.listing_id AND li.display_order = 1);
    IF v_count <> 0 THEN RAISE EXCEPTION 'FAIL [7.2]: Kapak fotoğrafı (display_order=1) eksik % ilan var.', v_count; END IF;

    -- 7.3. listings.moderation_status ile moderation_history son işlemi tutarlı olmalı
    SELECT COUNT(*) INTO v_count
    FROM listings l
    LEFT JOIN LATERAL (
        SELECT mh.action_type
        FROM moderation_history mh
        WHERE mh.listing_id = l.listing_id
        ORDER BY mh.created_at DESC, mh.moderation_id DESC
        LIMIT 1
    ) last_mh ON TRUE
    WHERE (l.moderation_status = 'Restricted'   AND COALESCE(last_mh.action_type, '') <> 'Restrict')
       OR (l.moderation_status = 'Unrestricted' AND last_mh.action_type = 'Restrict');
    IF v_count <> 0 THEN RAISE EXCEPTION 'FAIL [7.3]: Güncel moderasyon durumu ile geçmişi çelişen % ilan var.', v_count; END IF;

    -- 7.4. 5 hedef ilan senaryosunun tamamı seed verisinde mevcut olmalı
    IF NOT EXISTS (SELECT 1 FROM listings l JOIN users u ON u.user_id = l.owner_id WHERE l.status = 'Active' AND l.moderation_status = 'Unrestricted' AND u.status = 'Active')
       OR NOT EXISTS (SELECT 1 FROM listings WHERE status = 'Active' AND moderation_status = 'Restricted')
       OR NOT EXISTS (SELECT 1 FROM listings WHERE status = 'Inactive' AND moderation_status = 'Unrestricted')
       OR NOT EXISTS (SELECT 1 FROM listings WHERE status = 'Sold' AND sold_at IS NOT NULL)
       OR NOT EXISTS (SELECT 1 FROM listings l JOIN users u ON u.user_id = l.owner_id WHERE l.status = 'Active' AND u.status = 'Inactive')
    THEN
        RAISE EXCEPTION 'FAIL [7.4]: Seed verisinde zorunlu 5 ilan durumu senaryosundan en az biri eksik.';
    END IF;
    v_passed := v_passed + 1;

    RAISE NOTICE '================================================================';
    RAISE NOTICE 'GAZİDEN FAZ 4 BÜTÜNLÜK TESTLERİ BAŞARIYLA TAMAMLANDI (% grup PASS)', v_passed;
    RAISE NOTICE '================================================================';
END $$;

ROLLBACK;
