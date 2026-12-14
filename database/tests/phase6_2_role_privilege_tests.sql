-- =============================================================================
-- GAZİDEN — FAZ 6.2: gaziden_app Uygulama Rolü Yetki Doğrulama Testleri
-- Dosya     : database/tests/phase6_2_role_privilege_tests.sql
-- Çalıştırma: (Kullanıcı tarafından gaziden_app rolü ile çalıştırılır)
--   psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U gaziden_app -d gaziden_db -f database/tests/phase6_2_role_privilege_tests.sql
-- Güvenlik  : Tüm yazma testleri BEGIN ... ROLLBACK içinde çalışır;
--             seed verileri kalıcı olarak değiştirilmez.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    v_passed       INTEGER := 0;
    v_caught       BOOLEAN;
    v_role         RECORD;
    v_cnt          BIGINT;
    v_listing_id   INTEGER;
    v_vehicle_id   INTEGER;
    v_updated_at   TIMESTAMPTZ;
    v_mod_id       INTEGER;
    v_brand_id     INTEGER;
    v_model_id     INTEGER;
    v_user_id      INTEGER;
    v_png          BYTEA := decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64');
BEGIN
    -- =========================================================================
    -- 1. OTURUM VE ROL GÜVENLİK ÖZELLİKLERİ
    -- =========================================================================
    IF current_user <> 'gaziden_app' THEN
        RAISE EXCEPTION 'FAIL [1.1]: Bu test scripti gaziden_app rolü ile çalıştırılmalıdır (mevcut: %).', current_user;
    END IF;

    IF current_database() <> 'gaziden_db' THEN
        RAISE EXCEPTION 'FAIL [1.2]: Beklenen veritabanı gaziden_db, mevcut: %.', current_database();
    END IF;

    SELECT rolsuper, rolcreatedb, rolcreaterole, rolreplication, rolbypassrls, rolinherit
    INTO v_role
    FROM pg_roles
    WHERE rolname = 'gaziden_app';

    IF v_role.rolsuper OR v_role.rolcreatedb OR v_role.rolcreaterole
       OR v_role.rolreplication OR v_role.rolbypassrls OR v_role.rolinherit
    THEN
        RAISE EXCEPTION 'FAIL [1.3]: gaziden_app rolü yasaklı üst yetki veya INHERIT taşıyor.';
    END IF;

    SELECT COUNT(*) INTO v_cnt
    FROM pg_auth_members m
    JOIN pg_roles r ON r.oid = m.member
    WHERE r.rolname = 'gaziden_app';
    IF v_cnt <> 0 THEN
        RAISE EXCEPTION 'FAIL [1.4]: gaziden_app rolünün beklenmeyen % rol üyeliği var.', v_cnt;
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 2. TABLO / KOLON YETKİLERİ VE SATIR KİLİTLEME (FOR SHARE / FOR KEY SHARE)
    -- =========================================================================
    IF NOT has_column_privilege('gaziden_app', 'public.vehicle_categories', 'is_active', 'UPDATE')
       OR has_column_privilege('gaziden_app', 'public.vehicle_categories', 'name', 'UPDATE')
       OR has_table_privilege('gaziden_app', 'public.vehicle_categories', 'INSERT')
       OR has_table_privilege('gaziden_app', 'public.vehicle_categories', 'DELETE')
    THEN
        RAISE EXCEPTION 'FAIL [2.1]: vehicle_categories kolon/tablo yetkisi minimum kapsamla eşleşmiyor.';
    END IF;

    IF NOT has_column_privilege('gaziden_app', 'public.districts', 'name', 'UPDATE')
       OR has_column_privilege('gaziden_app', 'public.districts', 'city_id', 'UPDATE')
       OR has_table_privilege('gaziden_app', 'public.districts', 'INSERT')
       OR has_table_privilege('gaziden_app', 'public.districts', 'DELETE')
    THEN
        RAISE EXCEPTION 'FAIL [2.2]: districts kolon/tablo yetkisi minimum kapsamla eşleşmiyor.';
    END IF;

    IF has_table_privilege('gaziden_app', 'public.cities', 'UPDATE')
       OR has_table_privilege('gaziden_app', 'public.moderation_history', 'UPDATE')
       OR has_table_privilege('gaziden_app', 'public.listings', 'TRUNCATE')
    THEN
        RAISE EXCEPTION 'FAIL [2.3]: cities/moderation_history UPDATE veya listings TRUNCATE yetkisi olmamalı.';
    END IF;

    -- Gerçek satır kilitleme sorguları
    PERFORM 1 FROM vehicle_categories WHERE category_id = 1 FOR SHARE;
    PERFORM 1 FROM districts WHERE district_id = 1 FOR KEY SHARE;
    PERFORM 1 FROM users WHERE user_id = 1 FOR SHARE;
    PERFORM 1 FROM brands WHERE brand_id = 1 FOR SHARE;
    PERFORM 1 FROM vehicle_models WHERE model_id = 1 FOR SHARE;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 3. 6 VIEW ERİŞİMİ
    -- =========================================================================
    SELECT COUNT(*) INTO v_cnt FROM vw_visible_listings;
    SELECT COUNT(*) INTO v_cnt FROM vw_listing_details;
    SELECT COUNT(*) INTO v_cnt FROM vw_user_listing_statistics;
    SELECT COUNT(*) INTO v_cnt FROM vw_brand_statistics;
    SELECT COUNT(*) INTO v_cnt FROM vw_listing_favorite_counts;
    SELECT COUNT(*) INTO v_cnt FROM vw_restricted_listings;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 4. İLAN YAŞAM DÖNGÜSÜ + MODERASYON + FAVORİ (Stored Procedure'ler)
    -- =========================================================================
    CALL sp_create_listing(
        1, 45, 1, 1, '1.5 TSI Test', 2023::SMALLINT, 15000,
        'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
        1498, 150, 'Önden Çekiş', FALSE,
        'Gaziden App Rol Yetki Test İlanı',
        'Bu ilan gaziden_app rolünün gerçek yazma ve kilitleme yetkilerini doğrulamak içindir.',
        1350000.00, FALSE, TRUE,
        ARRAY[v_png], ARRAY['cover.png']::VARCHAR(255)[],
        ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
        v_listing_id, v_vehicle_id
    );
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;

    CALL sp_update_listing(
        1, v_listing_id, NULL, 45, 1, 1, '1.5 TSI Güncel', 2023::SMALLINT, 16000,
        'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
        1498, 150, 'Önden Çekiş', FALSE,
        'Gaziden App Güncellenmiş Yetki Test İlanı',
        'Bu ilan gaziden_app sp_update_listing yetkisini doğrulamak için güncellenmiştir.',
        1390000.00, TRUE, TRUE,
        FALSE, NULL, NULL, NULL, NULL,
        TRUE, v_updated_at
    );

    CALL sp_change_listing_status(1, v_listing_id, 'Inactive');
    CALL sp_change_listing_status(1, v_listing_id, 'Active');
    CALL sp_restrict_listing(100, v_listing_id, 'Uygunsuz içerik', 'Yetki testi', v_mod_id);
    CALL sp_remove_listing_restriction(100, v_listing_id, 'Yetki testi temizlik', v_mod_id);
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;

    INSERT INTO favorites (user_id, listing_id) VALUES (2, v_listing_id);
    DELETE FROM favorites WHERE user_id = 2 AND listing_id = v_listing_id;

    CALL sp_delete_listing(100, v_listing_id);
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 5. KATALOG VE KULLANICI İŞLEMLERİ
    -- =========================================================================
    INSERT INTO brands (name) VALUES ('RolTestMarka') RETURNING brand_id INTO v_brand_id;
    UPDATE brands SET is_active = FALSE WHERE brand_id = v_brand_id;
    INSERT INTO vehicle_models (brand_id, name) VALUES (v_brand_id, 'RolTestModel') RETURNING model_id INTO v_model_id;
    DELETE FROM vehicle_models WHERE model_id = v_model_id;
    DELETE FROM brands WHERE brand_id = v_brand_id;

    INSERT INTO users (first_name, last_name, email, phone, password_hash)
    VALUES ('Rol', 'Test', 'rol.test.user@example.com', '0532 000 11 22', '!TEST!')
    RETURNING user_id INTO v_user_id;
    CALL sp_change_user_status(100, v_user_id, 'Inactive');
    CALL sp_change_user_status(100, v_user_id, 'Active');
    CALL sp_change_user_role(100, v_user_id, 'Admin');
    CALL sp_change_user_role(100, v_user_id, 'User');
    CALL sp_delete_user(100, v_user_id);
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 6. 15 RAPOR FONKSİYONU EXECUTE YETKİSİ
    -- =========================================================================
    PERFORM * FROM fn_report_listing_status_distribution();
    PERFORM * FROM fn_report_listings_by_city(NULL, 'All');
    PERFORM * FROM fn_report_listings_by_fuel_type('All');
    PERFORM * FROM fn_report_listings_by_date_range(NULL, NULL, NULL, NULL, 'All');
    PERFORM * FROM fn_report_user_listing_counts(0, NULL);
    PERFORM * FROM fn_report_top_listing_users(5);
    PERFORM * FROM fn_report_user_role_status();
    PERFORM * FROM fn_report_brand_listing_counts(NULL, TRUE, 'All');
    PERFORM * FROM fn_report_brand_model_average_price(NULL, NULL, NULL, NULL, 1, 'VisibleOnly');
    PERFORM * FROM fn_report_listings_by_price_range(NULL, NULL, NULL, NULL, NULL, 'VisibleOnly');
    PERFORM * FROM fn_report_above_average_price(NULL, NULL, NULL, 'VisibleOnly');
    PERFORM * FROM fn_report_price_by_model_year(NULL, NULL, NULL, NULL, 'VisibleOnly');
    PERFORM * FROM fn_report_listing_favorites(5, 'All');
    PERFORM * FROM fn_report_restricted_listings(NULL, NULL, NULL);
    PERFORM * FROM fn_report_sold_listing_ratio();
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 7. YETKİSİZ DDL, TRUNCATE VE DİREKT REFERANS/AUDIT YAZMALARININ REDDİ (42501)
    -- =========================================================================
    v_caught := FALSE;
    BEGIN
        CREATE TABLE public.unauthorized_ddl_test (id INTEGER);
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.1]: gaziden_app public şemasında tablo oluşturabildi!'; END IF;

    v_caught := FALSE;
    BEGIN
        TRUNCATE TABLE public.favorites;
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.2]: gaziden_app TRUNCATE çalıştırabildi!'; END IF;

    v_caught := FALSE;
    BEGIN
        INSERT INTO public.cities (name, plate_code) VALUES ('TestŞehir', '99');
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.3]: gaziden_app cities tablosuna INSERT yapabildi!'; END IF;

    v_caught := FALSE;
    BEGIN
        UPDATE public.districts SET city_id = 1 WHERE district_id = 1;
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.4]: gaziden_app districts.city_id kolonunu güncelleyebildi!'; END IF;

    v_caught := FALSE;
    BEGIN
        UPDATE public.moderation_history SET note = 'Yetkisiz' WHERE moderation_id = 1;
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.5]: gaziden_app moderation_history üzerinde UPDATE yetkisine sahip!'; END IF;
    v_passed := v_passed + 1;

    RAISE NOTICE '================================================================';
    RAISE NOTICE 'GAZİDEN FAZ 6.2 ROL YETKİ TESTLERİ BAŞARIYLA TAMAMLANDI (% / 7 PASS)', v_passed;
    RAISE NOTICE '================================================================';
END $$;

ROLLBACK;
