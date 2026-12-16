-- =============================================================================
-- GAZİDEN — FAZ 7.3: İzole Kenar Durum Güvenlik Testleri (Pasif Kategori + Son Aktif Admin)
-- =============================================================================
-- Amaç:
--   Önceki canlı gaziden_db regresyonlarında seed verisini korumak için SKIPPED
--   bırakılan iki kritik iş kuralını yalnızca izole 'gaziden_test' veritabanında
--   BEGIN ... ROLLBACK içinde doğrulamak:
--     1) Pasif Kategori Koruması (yeni ilan reddi, mevcut ilan görünürlüğü ve
--        güncellemede mevcut pasif kategorinin korunup farklı pasif kategorinin reddi)
--     2) Son Aktif Admin Koruması (sp_change_user_status, sp_change_user_role,
--        doğrudan UPDATE status/role ve DELETE engeli)
--
-- Güvenlik:
--   - YALNIZCA 'gaziden_test' veritabanında çalışır; 'gaziden_db' veya başka bir
--     veritabanında çalışmayı reddeder.
--   - Tüm mutasyonlar BEGIN ... ROLLBACK içinde yürütülür; başlangıç verisi değişmez.
--
-- Çalıştırma (yalnızca gaziden_test üzerinde):
--   psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_test -f database/tests/phase7_3_skipped_edge_case_tests.sql
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    v_db                TEXT := current_database();
    v_png               BYTEA := decode('89504E470D0A1A0A0000000D49484452', 'hex');
    v_caught            BOOLEAN;
    v_passed            INTEGER := 0;
    v_listing_id        INTEGER;
    v_vehicle_id        INTEGER;
    v_updated_at        TIMESTAMPTZ;
    v_expected_upd      TIMESTAMPTZ;
    v_inactive_cat_id   INTEGER;
    v_visible_cnt       INTEGER;
    v_last_admin_id     INTEGER;
    v_other_admin       RECORD;
    v_active_admin_cnt  INTEGER;
BEGIN
    -- =========================================================================
    -- 0. VERİTABANI İZOLASYON KORUMASI (YALNIZCA gaziden_test)
    -- =========================================================================
    IF v_db <> 'gaziden_test' OR v_db = 'gaziden_db' THEN
        RAISE EXCEPTION 'GÜVENLİK ENGELİ: Bu test yalnızca izole ''gaziden_test'' veritabanında çalıştırılabilir (mevcut: %).', v_db;
    END IF;

    -- =========================================================================
    -- GRUP 1: PASİF KATEGORİ KORUMASI (Inactive Category Guard)
    -- =========================================================================
    INSERT INTO vehicle_categories (name, is_active)
    VALUES ('Faz73PasifKategori', FALSE)
    RETURNING category_id INTO v_inactive_cat_id;

    -- 1.1. Pasif kategori ile yeni ilan oluşturma reddedilmeli (P0001)
    v_caught := FALSE;
    BEGIN
        CALL sp_create_listing(
            1, 45, v_inactive_cat_id, 1, NULL, 2022::SMALLINT, 15000,
            'Benzin', 'Otomatik', 'Sedan', 'Beyaz', 'İkinci El',
            1498, 130, 'Önden Çekiş', FALSE,
            'Faz 7.3 Pasif Kategori Yeni İlan Denemesi',
            'Pasif araç kategorisi ile yeni ilan oluşturulamaması gerekir.',
            980000.00, FALSE, FALSE,
            ARRAY[v_png], ARRAY['cover.png']::VARCHAR(255)[], ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
            v_listing_id, v_vehicle_id
        );
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [1.1]: Pasif kategori ile sp_create_listing engellenmedi.';
    END IF;
    v_passed := v_passed + 1;

    -- 1.2. Mevcut aktif kategori (category_id=1, Otomobil) pasifleştirildiğinde
    --      mevcut görünür ilan (#1001) vw_visible_listings üzerinde görünmeye devam etmeli
    UPDATE vehicle_categories SET is_active = FALSE WHERE category_id = 1;

    SELECT COUNT(*) INTO v_visible_cnt
    FROM vw_visible_listings
    WHERE listing_id = 1001;

    IF v_visible_cnt <> 1 THEN
        RAISE EXCEPTION 'FAIL [1.2]: Kategori pasifleştirilince mevcut ilan (#1001) görünürlüğünü kaybetti.';
    END IF;
    v_passed := v_passed + 1;

    -- 1.3. Mevcut ilan (#1001, owner=1) kendi pasifleşmiş kategorisini (category_id=1)
    --      koruyarak sp_update_listing ile güncellenebilmeli
    SELECT updated_at INTO v_expected_upd FROM listings WHERE listing_id = 1001;

    CALL sp_update_listing(
        1, 1001, v_expected_upd, 45, 1, 1, '1.5 TSI', 2021::SMALLINT, 66000,
        'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
        1498, 130, 'Önden Çekiş', FALSE,
        'Faz 7.3 Mevcut Pasif Kategori Koruma Güncellemesi',
        'Mevcut pasif kategori korunarak yapılan güncelleme başarıyla tamamlanmalıdır.',
        1125000.00, FALSE, TRUE, FALSE,
        NULL, NULL, NULL, NULL,
        FALSE, v_updated_at
    );
    IF v_updated_at IS NULL THEN
        RAISE EXCEPTION 'FAIL [1.3]: Mevcut pasif kategori korunurken sp_update_listing updated_at döndürmedi.';
    END IF;
    v_passed := v_passed + 1;

    -- 1.4. Mevcut ilan (#1001) farklı bir pasif kategoriye (v_inactive_cat_id) geçirilememeli
    v_caught := FALSE;
    BEGIN
        CALL sp_update_listing(
            1, 1001, v_updated_at, 45, v_inactive_cat_id, 1, '1.5 TSI', 2021::SMALLINT, 66500,
            'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
            1498, 130, 'Önden Çekiş', FALSE,
            'Faz 7.3 Farklı Pasif Kategoriye Geçiş Denemesi',
            'Farklı bir pasif kategoriye geçiş sp_update_listing tarafından reddedilmelidir.',
            1130000.00, FALSE, TRUE, FALSE,
            NULL, NULL, NULL, NULL,
            FALSE, v_updated_at
        );
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [1.4]: Farklı bir pasif kategoriye geçiş engellenmedi.';
    END IF;
    v_passed := v_passed + 1;

    -- =========================================================================
    -- GRUP 2: SON AKTİF ADMİN KORUMASI (Last Active Admin Guard)
    -- =========================================================================
    SELECT MIN(user_id) INTO v_last_admin_id
    FROM users
    WHERE role = 'Admin' AND status = 'Active';

    IF v_last_admin_id IS NULL THEN
        RAISE EXCEPTION 'FAIL [2.0]: gaziden_test içinde aktif Admin bulunamadı.';
    END IF;

    -- Diğer tüm aktif Admin hesaplarını geçici olarak pasifleştir (yalnızca 1 aktif Admin kalsın)
    FOR v_other_admin IN
        SELECT user_id
        FROM users
        WHERE role = 'Admin' AND status = 'Active' AND user_id <> v_last_admin_id
        ORDER BY user_id
    LOOP
        CALL sp_change_user_status(v_last_admin_id, v_other_admin.user_id, 'Inactive');
    END LOOP;

    SELECT COUNT(*) INTO v_active_admin_cnt
    FROM users
    WHERE role = 'Admin' AND status = 'Active';

    IF v_active_admin_cnt <> 1 THEN
        RAISE EXCEPTION 'FAIL [2.0]: Beklenen aktif Admin sayısı 1, bulunan: %.', v_active_admin_cnt;
    END IF;

    -- 2.1. sp_change_user_status ile son aktif Admin pasifleştirilememeli
    v_caught := FALSE;
    BEGIN
        CALL sp_change_user_status(v_last_admin_id, v_last_admin_id, 'Inactive');
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [2.1]: Son aktif Admin sp_change_user_status ile pasifleştirildi.';
    END IF;
    v_passed := v_passed + 1;

    -- 2.2. sp_change_user_role ile son aktif Admin User rolüne düşürülememeli
    v_caught := FALSE;
    BEGIN
        CALL sp_change_user_role(v_last_admin_id, v_last_admin_id, 'User');
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [2.2]: Son aktif Admin sp_change_user_role ile düşürüldü.';
    END IF;
    v_passed := v_passed + 1;

    -- 2.3. Doğrudan UPDATE users SET status = 'Inactive' trigger ile engellenmeli
    v_caught := FALSE;
    BEGIN
        UPDATE users SET status = 'Inactive' WHERE user_id = v_last_admin_id;
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [2.3]: Doğrudan UPDATE status trigger tarafından engellenmedi.';
    END IF;
    v_passed := v_passed + 1;

    -- 2.4. Doğrudan UPDATE users SET role = 'User' trigger ile engellenmeli
    v_caught := FALSE;
    BEGIN
        UPDATE users SET role = 'User' WHERE user_id = v_last_admin_id;
    EXCEPTION WHEN raise_exception THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [2.4]: Doğrudan UPDATE role trigger tarafından engellenmedi.';
    END IF;
    v_passed := v_passed + 1;

    -- 2.5. Son aktif Admin doğrudan DELETE ile silinememeli (trigger P0001 veya FK 23503)
    v_caught := FALSE;
    BEGIN
        DELETE FROM users WHERE user_id = v_last_admin_id;
    EXCEPTION WHEN raise_exception OR foreign_key_violation THEN
        v_caught := TRUE;
    END;
    IF NOT v_caught THEN
        RAISE EXCEPTION 'FAIL [2.5]: Son aktif Admin silme işlemi engellenmedi.';
    END IF;
    v_passed := v_passed + 1;

    RAISE NOTICE 'FAZ 7.3 EDGE-CASE TESTS: % / 9 PASS (Database=%, ROLLBACK uygulanacak)', v_passed, v_db;
END $$;

ROLLBACK;
