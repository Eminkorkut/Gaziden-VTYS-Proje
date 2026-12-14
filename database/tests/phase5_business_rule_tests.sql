-- =============================================================================
-- GAZİDEN — FAZ 5: İş Kuralları, Procedure, Trigger ve View Testleri
-- Dosya     : database/tests/phase5_business_rule_tests.sql
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/tests/phase5_business_rule_tests.sql
-- Güvenlik  : Tüm test mutasyonları BEGIN ... ROLLBACK içinde çalışır;
--             ertelenmiş constraint trigger'lar SET CONSTRAINTS ALL IMMEDIATE
--             ile transaction içinde gerçekten tetiklenerek doğrulanır.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    v_passed        INTEGER := 0;
    v_count         INTEGER;
    v_caught        BOOLEAN;
    v_listing_id    INTEGER;
    v_vehicle_id    INTEGER;
    v_mod_id        INTEGER;
    v_updated_at    TIMESTAMPTZ;
    v_updated_at_2  TIMESTAMPTZ;
    v_sold_at_1     TIMESTAMPTZ;
    v_sold_at_2     TIMESTAMPTZ;
    v_tmp_brand_id  INTEGER;
    v_tmp_model_id  INTEGER;
    v_tmp_cat_id    INTEGER;
    v_tmp_user_id   INTEGER;
    v_png           BYTEA := decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64');
BEGIN
    -- =========================================================================
    -- 1. PROCEDURE VE VIEW ENVANTER KONTROLÜ
    -- =========================================================================
    SELECT COUNT(*) INTO v_count
    FROM pg_proc p
    JOIN pg_namespace n ON n.oid = p.pronamespace
    WHERE n.nspname = 'public' AND p.prokind = 'p'
      AND p.proname IN (
          'sp_create_listing','sp_update_listing','sp_delete_listing',
          'sp_change_listing_status','sp_change_user_role','sp_change_user_status',
          'sp_restrict_listing','sp_remove_listing_restriction','sp_delete_user'
      );
    IF v_count <> 9 THEN
        RAISE EXCEPTION 'FAIL [1.1]: Beklenen Stored Procedure sayısı 9, bulunan: %', v_count;
    END IF;

    SELECT COUNT(*) INTO v_count
    FROM information_schema.views
    WHERE table_schema = 'public'
      AND table_name IN (
          'vw_visible_listings','vw_listing_details','vw_user_listing_statistics',
          'vw_brand_statistics','vw_listing_favorite_counts','vw_restricted_listings'
      );
    IF v_count <> 6 THEN
        RAISE EXCEPTION 'FAIL [1.2]: Beklenen View sayısı 6, bulunan: %', v_count;
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 2. YETKİLENDİRME VE İLAN OLUŞTURMA (sp_create_listing)
    -- =========================================================================

    -- 2.1. Geçerli taşıt + ilan + 2 fotoğraf oluşturma
    CALL sp_create_listing(
        1, 45, 1, 1, '1.5 TSI R-Line', 2023::SMALLINT, 25000,
        'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
        1498, 150, 'Önden Çekiş', FALSE,
        'Faz 5 Test Geçerli Volkswagen Golf İlanı',
        'Bu ilan Faz 5 stored procedure doğrulaması için transaction içinde oluşturulmuştur.',
        1450000.00, FALSE, TRUE,
        ARRAY[v_png, v_png],
        ARRAY['cover.png','front.png']::VARCHAR(255)[],
        ARRAY['image/png','image/png']::VARCHAR(50)[],
        ARRAY[1, 2]::SMALLINT[],
        v_listing_id, v_vehicle_id
    );
    IF v_listing_id IS NULL OR v_vehicle_id IS NULL THEN
        RAISE EXCEPTION 'FAIL [2.1]: sp_create_listing kimlik döndürmedi.';
    END IF;
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;
    v_passed := v_passed + 1;

    -- 2.2. Pasif kullanıcı (user_id=21) ilan oluşturamamalı
    v_caught := FALSE;
    BEGIN
        CALL sp_create_listing(
            21, 45, 1, 1, NULL, 2022::SMALLINT, 10000,
            'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
            1498, 130, 'Önden Çekiş', FALSE,
            'Pasif Kullanıcı İlan Denemesi Testi',
            'Pasif hesap tarafından oluşturulamaması gereken test açıklamasıdır.',
            950000.00, FALSE, FALSE,
            ARRAY[v_png], ARRAY['c.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
            v_listing_id, v_vehicle_id
        );
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.2]: Pasif kullanıcının ilan oluşturması engellenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.3. Pasif marka / model / kategori ile ilan oluşturulamamalı
    INSERT INTO brands (name, is_active) VALUES ('PasifTestMarka', FALSE) RETURNING brand_id INTO v_tmp_brand_id;
    INSERT INTO vehicle_models (brand_id, name, is_active) VALUES (v_tmp_brand_id, 'PasifTestModel', TRUE) RETURNING model_id INTO v_tmp_model_id;
    INSERT INTO vehicle_categories (name, is_active) VALUES ('PasifKategori', FALSE) RETURNING category_id INTO v_tmp_cat_id;

    v_caught := FALSE;
    BEGIN
        CALL sp_create_listing(
            1, v_tmp_model_id, 1, 1, NULL, 2022::SMALLINT, 10000,
            'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'İkinci El',
            1400, 110, 'Önden Çekiş', FALSE,
            'Pasif Marka İlan Denemesi Testi',
            'Pasif marka ile yeni ilan oluşturulamamalıdır açıklaması.',
            900000.00, FALSE, FALSE,
            ARRAY[v_png], ARRAY['c.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
            v_listing_id, v_vehicle_id
        );
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.3a]: Pasif marka ile ilan engellenmedi.'; END IF;

    v_caught := FALSE;
    BEGIN
        CALL sp_create_listing(
            1, 45, v_tmp_cat_id, 1, NULL, 2022::SMALLINT, 10000,
            'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'İkinci El',
            1400, 110, 'Önden Çekiş', FALSE,
            'Pasif Kategori İlan Denemesi Testi',
            'Pasif kategori ile yeni ilan oluşturulamamalıdır açıklaması.',
            900000.00, FALSE, FALSE,
            ARRAY[v_png], ARRAY['c.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
            v_listing_id, v_vehicle_id
        );
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.3b]: Pasif kategori ile ilan engellenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- 2.4. Fotoğrafsız ve kapaksız (display_order=1 yok) ilan reddedilmeli
    v_caught := FALSE;
    BEGIN
        CALL sp_create_listing(
            1, 45, 1, 1, NULL, 2022::SMALLINT, 10000,
            'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'İkinci El',
            1400, 110, 'Önden Çekiş', FALSE,
            'Kapaksız Fotoğraf İlan Denemesi',
            'Kapak fotoğrafı (display_order=1) olmadan ilan oluşturulamamalıdır.',
            900000.00, FALSE, FALSE,
            ARRAY[v_png], ARRAY['c.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[2]::SMALLINT[],
            v_listing_id, v_vehicle_id
        );
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [2.4]: Kapaksız ilan oluşturma engellenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 3. İLAN DÜZENLEME VE OPTIMISTIC CONCURRENCY (sp_update_listing)
    -- =========================================================================

    -- 3.1. Yetkisiz kullanıcı (user_id=2) başka kullanıcının ilanını (#1001, owner=1) düzenleyememeli
    v_caught := FALSE;
    BEGIN
        CALL sp_update_listing(
            2, 1001, NULL, 45, 1, 1, '1.5 TSI', 2021::SMALLINT, 65000,
            'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
            1498, 130, 'Önden Çekiş', FALSE,
            'Yetkisiz Düzenleme Denemesi İlanı',
            'Yetkisiz kullanıcı başkasının ilanını düzenleyememelidir.',
            1100000.00, FALSE, FALSE, FALSE, NULL, NULL, NULL, NULL, FALSE, v_updated_at
        );
    EXCEPTION WHEN insufficient_privilege THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.1]: Yetkisiz düzenleme 42501 ile engellenmedi.'; END IF;

    -- 3.2. Sold ilan (#1052) düzenlenememeli
    v_caught := FALSE;
    BEGIN
        CALL sp_update_listing(
            1, 1052, NULL, 30, 1, 20, '1.2 Edition', 2021::SMALLINT, 49000,
            'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
            1199, 100, 'Önden Çekiş', FALSE,
            'Satıldı İlan Düzenleme Denemesi',
            'Satıldı durumundaki ilan hiçbir şekilde düzenlenememelidir.',
            850000.00, FALSE, FALSE, FALSE, NULL, NULL, NULL, NULL, FALSE, v_updated_at
        );
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.2]: Sold ilan düzenleme engellenmedi.'; END IF;

    -- 3.3. Yetkili düzenleme + optimistic concurrency çakışması (40001) + yeni pasif model reddi
    CALL sp_update_listing(
        1, v_listing_id, NULL, 45, 1, 1, '1.5 TSI R-Line Güncel', 2023::SMALLINT, 26000,
        'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
        1498, 150, 'Önden Çekiş', FALSE,
        'Faz 5 Güncellenmiş Volkswagen Golf İlanı',
        'Bu ilan optimistic concurrency testi için güncellenmiştir ve geçerlidir.',
        1490000.00, TRUE, TRUE, TRUE,
        ARRAY[v_png], ARRAY['new_cover.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
        TRUE, v_updated_at
    );
    IF v_updated_at IS NULL THEN RAISE EXCEPTION 'FAIL [3.3a]: sp_update_listing updated_at döndürmedi.'; END IF;

    -- Eski expected_updated_at (NULL) ile tekrar çağrı 40001 serialization_failure vermeli
    v_caught := FALSE;
    BEGIN
        CALL sp_update_listing(
            1, v_listing_id, NULL, 45, 1, 1, '1.5 TSI', 2023::SMALLINT, 26500,
            'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
            1498, 150, 'Önden Çekiş', FALSE,
            'Eski Sürümle Çakışmalı Güncelleme',
            'Eski updated_at ile yapılan güncelleme reddedilmelidir.',
            1500000.00, TRUE, TRUE, FALSE, NULL, NULL, NULL, NULL, TRUE, v_updated_at_2
        );
    EXCEPTION WHEN serialization_failure THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [3.3b]: Optimistic concurrency çakışması (40001) yakalanmadı.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 4. DURUM GEÇİŞLERİ VE MODERASYON (sp_change_listing_status, sp_restrict_listing, sp_remove_listing_restriction)
    -- =========================================================================

    -- 4.1. Active -> Inactive -> Restrict -> Inactive->Active reddi -> RemoveRestriction -> Active -> Sold -> Sold->Active reddi
    CALL sp_change_listing_status(1, v_listing_id, 'Inactive');
    CALL sp_restrict_listing(100, v_listing_id, 'Diğer', 'Faz 5 test kısıtlaması.', v_mod_id);
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;

    -- Kısıtlı Inactive ilan Active yapılamamalı
    v_caught := FALSE;
    BEGIN
        CALL sp_change_listing_status(1, v_listing_id, 'Active');
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.1a]: Kısıtlı Inactive ilanın Active yapılması engellenmedi.'; END IF;

    -- Mükerrer Restrict engellenmeli
    v_caught := FALSE;
    BEGIN
        CALL sp_restrict_listing(100, v_listing_id, 'Uygunsuz içerik', NULL, v_mod_id);
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.1b]: Mükerrer Restrict engellenmedi.'; END IF;

    -- Kısıtlama kaldırma: ilan hâlâ Inactive kalmalı (otomatik Active olmamalı)
    CALL sp_remove_listing_restriction(100, v_listing_id, 'Düzeltildi.', v_mod_id);
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;

    PERFORM 1 FROM listings WHERE listing_id = v_listing_id AND status = 'Inactive' AND moderation_status = 'Unrestricted';
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [4.1c]: Kısıtlama kaldırılınca status Inactive korunmadı.'; END IF;

    -- Mükerrer RemoveRestriction engellenmeli
    v_caught := FALSE;
    BEGIN
        CALL sp_remove_listing_restriction(100, v_listing_id, NULL, v_mod_id);
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.1d]: Mükerrer RemoveRestriction engellenmedi.'; END IF;

    -- Inactive -> Active -> Sold (sold_at otomatik dolmalı) -> Sold no-op (sold_at değişmemeli) -> Sold->Active reddi
    CALL sp_change_listing_status(1, v_listing_id, 'Active');
    CALL sp_change_listing_status(1, v_listing_id, 'Sold');
    SELECT sold_at INTO v_sold_at_1 FROM listings WHERE listing_id = v_listing_id;
    IF v_sold_at_1 IS NULL THEN RAISE EXCEPTION 'FAIL [4.1e]: Sold geçişinde sold_at otomatik atanmadı.'; END IF;

    CALL sp_change_listing_status(1, v_listing_id, 'Sold');
    SELECT sold_at INTO v_sold_at_2 FROM listings WHERE listing_id = v_listing_id;
    IF v_sold_at_2 IS DISTINCT FROM v_sold_at_1 THEN RAISE EXCEPTION 'FAIL [4.1f]: Sold no-op mevcut sold_at değerini değiştirdi.'; END IF;

    v_caught := FALSE;
    BEGIN
        CALL sp_change_listing_status(1, v_listing_id, 'Active');
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [4.1g]: Sold -> Active dönüşü engellenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 5. İLAN SİLME (sp_delete_listing) VE SAHİPSİZ TAŞIT KONTROLÜ
    -- =========================================================================
    INSERT INTO favorites (user_id, listing_id) VALUES (2, v_listing_id);
    CALL sp_delete_listing(100, v_listing_id);
    SET CONSTRAINTS ALL IMMEDIATE;
    SET CONSTRAINTS ALL DEFERRED;

    IF EXISTS (SELECT 1 FROM listings WHERE listing_id = v_listing_id)
       OR EXISTS (SELECT 1 FROM vehicles WHERE vehicle_id = v_vehicle_id)
       OR EXISTS (SELECT 1 FROM listing_images WHERE listing_id = v_listing_id)
       OR EXISTS (SELECT 1 FROM favorites WHERE listing_id = v_listing_id)
       OR EXISTS (SELECT 1 FROM moderation_history WHERE listing_id = v_listing_id)
    THEN
        RAISE EXCEPTION 'FAIL [5.1]: sp_delete_listing ilişkili kayıtları tam temizlemedi.';
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 6. SON AKTİF YÖNETİCİ KORUMASI (sp_change_user_role, sp_change_user_status, sp_delete_user)
    -- =========================================================================
    -- Yönetici kendi rolünü değiştiremez / pasifleştiremez / silemez
    v_caught := FALSE;
    BEGIN
        CALL sp_change_user_role(100, 100, 'User');
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.1a]: Yönetici kendi rolünü değiştirebildi.'; END IF;

    v_caught := FALSE;
    BEGIN
        CALL sp_change_user_status(100, 100, 'Inactive');
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.1b]: Yönetici kendi hesabını pasifleştirebildi.'; END IF;

    -- İkinci aktif admini (#101) pasifleştirince #100 tek aktif admin kalır; doğrudan SQL ile de pasifleştirilememeli
    CALL sp_change_user_status(100, 101, 'Inactive');
    v_caught := FALSE;
    BEGIN
        UPDATE users SET status = 'Inactive' WHERE user_id = 100;
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [6.1c]: Son aktif yönetici doğrudan SQL ile pasifleştirildi.'; END IF;

    -- Güvenli kullanıcı silme: ilanı ve moderasyonu olmayan kullanıcı silinebilir (favorisi CASCADE temizlenir)
    INSERT INTO users (first_name, last_name, email, phone, password_hash)
    VALUES ('Silinebilir', 'Üye', 'deletable.phase5@example.com', '0532 999 88 77', '!TEST!')
    RETURNING user_id INTO v_tmp_user_id;
    INSERT INTO favorites (user_id, listing_id) VALUES (v_tmp_user_id, 1001);
    CALL sp_delete_user(100, v_tmp_user_id);
    IF EXISTS (SELECT 1 FROM users WHERE user_id = v_tmp_user_id)
       OR EXISTS (SELECT 1 FROM favorites WHERE user_id = v_tmp_user_id)
    THEN
        RAISE EXCEPTION 'FAIL [6.1d]: sp_delete_user kullanıcı veya favorisini temizlemedi.';
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 7. TRIGGER KORUMALARI (Gelecek Yıl, Model Marka Taşıma, Son Fotoğraf, Sahipsiz Vehicle)
    -- =========================================================================
    -- 7.1. Gelecek model yılı reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
        VALUES (45, 1, (EXTRACT(YEAR FROM CURRENT_DATE)::INT + 1)::SMALLINT, 0, 'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'Sıfır');
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.1]: Gelecek model yılı reddedilmedi.'; END IF;

    -- 7.2. Kullanılmış modelin markası (#45 Golf -> brand_id=1) değiştirilememeli
    v_caught := FALSE;
    BEGIN
        UPDATE vehicle_models SET brand_id = 1 WHERE model_id = 45;
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.2]: Kullanılmış modelin marka değişikliği engellenmedi.'; END IF;

    -- 7.3. İlanın son fotoğrafı (#1002'nin tek fotoğrafı) silindiğinde ertelenmiş constraint trigger hata vermeli
    v_caught := FALSE;
    BEGIN
        DELETE FROM listing_images WHERE listing_id = 1002;
        SET CONSTRAINTS trg_listing_images_integrity IMMEDIATE;
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    SET CONSTRAINTS ALL DEFERRED;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.3]: Son fotoğraf silme ertelenmiş kontrolü tetiklenmedi.'; END IF;

    -- 7.4. Sahipsiz vehicle kaydı ertelenmiş constraint trigger ile reddedilmeli
    v_caught := FALSE;
    BEGIN
        INSERT INTO vehicles (model_id, category_id, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition)
        VALUES (45, 1, 2022, 10000, 'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'İkinci El');
        SET CONSTRAINTS trg_vehicle_require_listing IMMEDIATE;
    EXCEPTION WHEN raise_exception THEN v_caught := TRUE;
    END;
    SET CONSTRAINTS ALL DEFERRED;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [7.4]: Sahipsiz vehicle ertelenmiş kontrolü tetiklenmedi.'; END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- 8. MERKEZİ GÖRÜNÜRLÜK VIEW TESTLERİ (vw_visible_listings)
    -- Seed verisinde: 18 toplam ilandan 1011 (Restricted), 1015 (pasif sahip #21),
    -- 1051 (Inactive), 1052 (Sold) hariç tam 14 ilan görünür olmalıdır.
    -- =========================================================================
    SELECT COUNT(*) INTO v_count FROM vw_visible_listings;
    IF v_count <> 14 THEN
        RAISE EXCEPTION 'FAIL [8.1]: vw_visible_listings beklenen 14 ilan yerine % döndürdü.', v_count;
    END IF;

    IF EXISTS (SELECT 1 FROM vw_visible_listings WHERE listing_id IN (1011, 1015, 1051, 1052)) THEN
        RAISE EXCEPTION 'FAIL [8.2]: Gizli olması gereken ilanlardan biri vw_visible_listings içinde göründü.';
    END IF;

    -- Marka pasifleştirildiğinde mevcut görünür ilan (#1001, Volkswagen=12) görünür kalmalı
    UPDATE brands SET is_active = FALSE WHERE brand_id = 12;
    IF NOT EXISTS (SELECT 1 FROM vw_visible_listings WHERE listing_id = 1001) THEN
        RAISE EXCEPTION 'FAIL [8.3]: Pasif marka mevcut ilanın görünürlüğünü hatalı şekilde kapattı.';
    END IF;
    v_passed := v_passed + 1;

    RAISE NOTICE '================================================================';
    RAISE NOTICE 'GAZİDEN FAZ 5 İŞ KURALI TESTLERİ BAŞARIYLA TAMAMLANDI (% grup PASS)', v_passed;
    RAISE NOTICE '================================================================';
END $$;

ROLLBACK;
