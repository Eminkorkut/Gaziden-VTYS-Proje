-- =============================================================================
-- GAZİDEN — FAZ 5: Yardımcı Fonksiyonlar ve Stored Procedure'ler (05_procedures.sql)
-- =============================================================================
-- Amaç      : 3 merkezi yetkilendirme yardımcı fonksiyonu ve 9 atomik Stored
--             Procedure (CREATE PROCEDURE / CALL) implementasyonu.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/05_procedures.sql
-- Transaction: Hiçbir procedure kendi içinde COMMIT veya ROLLBACK yapmaz;
--              transaction sınırı çağıran istemci tarafından yönetilir.
-- Ortak Yönetici Kilidi: pg_advisory_xact_lock(740001)
-- Güvenlik Sınırı: p_actor_user_id tek başına kimlik doğrulaması sağlamaz;
--                  Faz 6'da doğrulanmış C# oturum bağlamından aktarılacaktır.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- BÖLÜM 1: MERKEZİ YETKİLENDİRME YARDIMCI FONKSİYONLARI (3 Fonksiyon)
-- =============================================================================

-- -----------------------------------------------------------------------------
-- fn_assert_active_user(p_user_id)
-- Kullanıcının mevcut ve Active olduğunu doğrular; status/role sütunlarının
-- eşzamanlı UPDATE (FOR NO KEY UPDATE) işlemlerine karşı FOR SHARE kilidi alır.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_assert_active_user(p_user_id INTEGER)
RETURNS VARCHAR
LANGUAGE plpgsql
AS $$
DECLARE
    v_role   VARCHAR(20);
    v_status VARCHAR(20);
BEGIN
    IF p_user_id IS NULL OR p_user_id <= 0 THEN
        RAISE EXCEPTION 'Geçersiz kullanıcı kimliği.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT u.role, u.status
    INTO v_role, v_status
    FROM users u
    WHERE u.user_id = p_user_id
    FOR SHARE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Kullanıcı bulunamadı (user_id=%).', p_user_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_status <> 'Active' THEN
        RAISE EXCEPTION 'Pasif durumdaki kullanıcı hesabı ile işlem yapılamaz (user_id=%).', p_user_id
            USING ERRCODE = 'P0001';
    END IF;

    RETURN v_role;
END;
$$;

-- -----------------------------------------------------------------------------
-- fn_assert_active_admin(p_admin_user_id)
-- Kullanıcının mevcut, Active ve Admin rolünde olduğunu doğrular.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_assert_active_admin(p_admin_user_id INTEGER)
RETURNS VOID
LANGUAGE plpgsql
AS $$
DECLARE
    v_role VARCHAR(20);
BEGIN
    v_role := fn_assert_active_user(p_admin_user_id);

    IF v_role <> 'Admin' THEN
        RAISE EXCEPTION 'Bu işlem yalnızca aktif yönetici (Admin) yetkisine sahip kullanıcılar tarafından gerçekleştirilebilir.'
            USING ERRCODE = '42501';
    END IF;
END;
$$;

-- -----------------------------------------------------------------------------
-- fn_assert_listing_owner(p_actor_user_id, p_listing_id, p_allow_admin)
-- Aktif kullanıcıyı doğrular; p_allow_admin = TRUE ise aktif Admin veya ilan
-- sahibine, FALSE ise yalnızca ilan sahibine izin verir.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_assert_listing_owner(
    p_actor_user_id INTEGER,
    p_listing_id    INTEGER,
    p_allow_admin   BOOLEAN DEFAULT FALSE
)
RETURNS VARCHAR
LANGUAGE plpgsql
AS $$
DECLARE
    v_actor_role VARCHAR(20);
    v_owner_id   INTEGER;
BEGIN
    v_actor_role := fn_assert_active_user(p_actor_user_id);

    SELECT l.owner_id
    INTO v_owner_id
    FROM listings l
    WHERE l.listing_id = p_listing_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'İlan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_owner_id <> p_actor_user_id AND NOT (p_allow_admin AND v_actor_role = 'Admin') THEN
        RAISE EXCEPTION 'Bu ilan üzerinde işlem yapma yetkiniz bulunmamaktadır (listing_id=%).', p_listing_id
            USING ERRCODE = '42501';
    END IF;

    RETURN v_actor_role;
END;
$$;

-- =============================================================================
-- BÖLÜM 2: STORED PROCEDURE'LER (9 Procedure)
-- =============================================================================

-- -----------------------------------------------------------------------------
-- SP 01: sp_create_listing
-- Yeni taşıt, ilan ve 1-10 fotoğraf koleksiyonunu atomik olarak oluşturur.
-- Fotoğraf sözleşmesi: paralel diziler (BYTEA[], VARCHAR[], VARCHAR[], SMALLINT[])
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_create_listing(
    IN  p_actor_user_id           INTEGER,
    IN  p_model_id                INTEGER,
    IN  p_category_id             INTEGER,
    IN  p_district_id             INTEGER,
    IN  p_trim_level              VARCHAR(80),
    IN  p_model_year              SMALLINT,
    IN  p_mileage                 INTEGER,
    IN  p_fuel_type               VARCHAR(30),
    IN  p_transmission            VARCHAR(30),
    IN  p_body_type               VARCHAR(30),
    IN  p_color                   VARCHAR(30),
    IN  p_vehicle_condition       VARCHAR(30),
    IN  p_engine_displacement_cc  INTEGER,
    IN  p_engine_power_hp         INTEGER,
    IN  p_drive_type              VARCHAR(30),
    IN  p_has_heavy_damage_record BOOLEAN,
    IN  p_title                   VARCHAR(150),
    IN  p_description             TEXT,
    IN  p_price                   NUMERIC(12, 2),
    IN  p_is_exchange_available   BOOLEAN,
    IN  p_has_warranty            BOOLEAN,
    IN  p_image_data              BYTEA[],
    IN  p_image_file_names        VARCHAR(255)[],
    IN  p_image_mime_types        VARCHAR(50)[],
    IN  p_image_display_orders    SMALLINT[],
    OUT o_listing_id              INTEGER,
    OUT o_vehicle_id              INTEGER
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_model_active    BOOLEAN;
    v_brand_active    BOOLEAN;
    v_category_active BOOLEAN;
    v_img_count       INTEGER;
    v_has_cover       BOOLEAN := FALSE;
    v_i               INTEGER;
    v_clean_disp      INTEGER;
BEGIN
    -- 1. Aktif kullanıcı kontrolü
    PERFORM fn_assert_active_user(p_actor_user_id);

    -- 2. Katalog kullanılabilirlik kontrolü (is_active üzerindeki FOR NO KEY UPDATE'e karşı FOR SHARE)
    SELECT vm.is_active, b.is_active
    INTO v_model_active, v_brand_active
    FROM vehicle_models vm
    JOIN brands b ON b.brand_id = vm.brand_id
    WHERE vm.model_id = p_model_id
    FOR SHARE OF vm, b;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Seçilen taşıt modeli katalogda bulunamadı (model_id=%).', p_model_id
            USING ERRCODE = 'P0001';
    END IF;

    IF NOT v_brand_active OR NOT v_model_active THEN
        RAISE EXCEPTION 'Pasif durumdaki marka veya model ile yeni ilan oluşturulamaz.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT vc.is_active
    INTO v_category_active
    FROM vehicle_categories vc
    WHERE vc.category_id = p_category_id
    FOR SHARE;

    IF NOT FOUND OR NOT v_category_active THEN
        RAISE EXCEPTION 'Seçilen taşıt kategorisi geçersiz veya pasif (category_id=%).', p_category_id
            USING ERRCODE = 'P0001';
    END IF;

    -- 3. İlçe referans kontrolü
    PERFORM 1 FROM districts d WHERE d.district_id = p_district_id FOR KEY SHARE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Seçilen ilçe bulunamadı (district_id=%).', p_district_id
            USING ERRCODE = 'P0001';
    END IF;

    -- 4. Fotoğraf koleksiyonu doğrulaması (1-10 adet, eşit dizi uzunluğu, display_order=1 zorunlu)
    v_img_count := COALESCE(array_length(p_image_data, 1), 0);
    IF v_img_count < 1 OR v_img_count > 10 THEN
        RAISE EXCEPTION 'İlan en az 1, en fazla 10 fotoğraf içermelidir (verilen=%).', v_img_count
            USING ERRCODE = 'P0001';
    END IF;

    IF COALESCE(array_length(p_image_file_names, 1), 0) <> v_img_count
       OR COALESCE(array_length(p_image_mime_types, 1), 0) <> v_img_count
       OR COALESCE(array_length(p_image_display_orders, 1), 0) <> v_img_count
    THEN
        RAISE EXCEPTION 'Fotoğraf parametre dizilerinin uzunlukları birbiriyle eşit olmalıdır.'
            USING ERRCODE = 'P0001';
    END IF;

    FOR v_i IN 1..v_img_count LOOP
        IF p_image_display_orders[v_i] = 1 THEN
            v_has_cover := TRUE;
        END IF;
    END LOOP;

    IF NOT v_has_cover THEN
        RAISE EXCEPTION 'İlan fotoğrafları arasında display_order = 1 olan kapak fotoğrafı bulunmalıdır.'
            USING ERRCODE = 'P0001';
    END IF;

    -- 5. Elektrikli araç motor hacmi normalizasyonu
    v_clean_disp := CASE WHEN p_fuel_type = 'Elektrik' THEN NULL ELSE p_engine_displacement_cc END;

    -- 6. vehicles kaydı
    INSERT INTO vehicles (
        model_id, category_id, trim_level, model_year, mileage,
        fuel_type, transmission, body_type, color, vehicle_condition,
        engine_displacement_cc, engine_power_hp, drive_type, has_heavy_damage_record
    ) VALUES (
        p_model_id, p_category_id, NULLIF(BTRIM(p_trim_level), ''), p_model_year, p_mileage,
        p_fuel_type, p_transmission, p_body_type, p_color, p_vehicle_condition,
        v_clean_disp, p_engine_power_hp, NULLIF(BTRIM(p_drive_type), ''), p_has_heavy_damage_record
    )
    RETURNING vehicle_id INTO o_vehicle_id;

    -- 7. listings kaydı (Active & Unrestricted)
    INSERT INTO listings (
        owner_id, vehicle_id, district_id, title, description, price,
        status, moderation_status, is_exchange_available, has_warranty
    ) VALUES (
        p_actor_user_id, o_vehicle_id, p_district_id, BTRIM(p_title), BTRIM(p_description), p_price,
        'Active', 'Unrestricted', p_is_exchange_available, p_has_warranty
    )
    RETURNING listing_id INTO o_listing_id;

    -- 8. listing_images kayıtları
    FOR v_i IN 1..v_img_count LOOP
        INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
        VALUES (
            o_listing_id,
            p_image_data[v_i],
            BTRIM(p_image_file_names[v_i]),
            BTRIM(p_image_mime_types[v_i]),
            p_image_display_orders[v_i]
        );
    END LOOP;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 02: sp_update_listing
-- Mevcut ilanı, ilişkili taşıtı ve fotoğraf koleksiyonunu atomik günceller.
-- Optimistic concurrency: p_check_concurrency = TRUE ise p_expected_updated_at
-- mevcut listings.updated_at ile NULL-safe karşılaştırılır.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_update_listing(
    IN    p_actor_user_id           INTEGER,
    IN    p_listing_id              INTEGER,
    IN    p_expected_updated_at     TIMESTAMPTZ,
    IN    p_model_id                INTEGER,
    IN    p_category_id             INTEGER,
    IN    p_district_id             INTEGER,
    IN    p_trim_level              VARCHAR(80),
    IN    p_model_year              SMALLINT,
    IN    p_mileage                 INTEGER,
    IN    p_fuel_type               VARCHAR(30),
    IN    p_transmission            VARCHAR(30),
    IN    p_body_type               VARCHAR(30),
    IN    p_color                   VARCHAR(30),
    IN    p_vehicle_condition       VARCHAR(30),
    IN    p_engine_displacement_cc  INTEGER,
    IN    p_engine_power_hp         INTEGER,
    IN    p_drive_type              VARCHAR(30),
    IN    p_has_heavy_damage_record BOOLEAN,
    IN    p_title                   VARCHAR(150),
    IN    p_description             TEXT,
    IN    p_price                   NUMERIC(12, 2),
    IN    p_is_exchange_available   BOOLEAN,
    IN    p_has_warranty            BOOLEAN,
    IN    p_replace_images          BOOLEAN,
    IN    p_image_data              BYTEA[],
    IN    p_image_file_names        VARCHAR(255)[],
    IN    p_image_mime_types        VARCHAR(50)[],
    IN    p_image_display_orders    SMALLINT[],
    IN    p_check_concurrency       BOOLEAN,
    OUT   o_updated_at              TIMESTAMPTZ
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_vehicle_id          INTEGER;
    v_listing_status      VARCHAR(20);
    v_current_updated_at  TIMESTAMPTZ;
    v_current_model_id    INTEGER;
    v_current_category_id INTEGER;
    v_model_active        BOOLEAN;
    v_brand_active        BOOLEAN;
    v_category_active     BOOLEAN;
    v_img_count           INTEGER;
    v_has_cover           BOOLEAN := FALSE;
    v_i                   INTEGER;
    v_clean_disp          INTEGER;
BEGIN
    -- 1. İlan satırını kilitle (owner + status + concurrency kontrolü öncesi)
    SELECT l.vehicle_id, l.status, l.updated_at
    INTO v_vehicle_id, v_listing_status, v_current_updated_at
    FROM listings l
    WHERE l.listing_id = p_listing_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Düzenlenecek ilan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    -- 2. Aktif sahip veya aktif Admin yetkisi
    PERFORM fn_assert_listing_owner(p_actor_user_id, p_listing_id, TRUE);

    -- 3. Sold durumundaki ilan düzenlenemez
    IF v_listing_status = 'Sold' THEN
        RAISE EXCEPTION 'Satıldı durumundaki ilanlar düzenlenemez (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    -- 4. NULL-safe Optimistic Concurrency kontrolü (NULL p_check_concurrency -> TRUE)
    IF COALESCE(p_check_concurrency, TRUE) AND (v_current_updated_at IS DISTINCT FROM p_expected_updated_at) THEN
        RAISE EXCEPTION 'İlan başka bir oturum tarafından güncellenmiş (optimistic concurrency çakışması, listing_id=%).', p_listing_id
            USING ERRCODE = '40001';
    END IF;

    -- 5. Taşıt satırını kilitle ve mevcut katalog kimliklerini oku
    SELECT v.model_id, v.category_id
    INTO v_current_model_id, v_current_category_id
    FROM vehicles v
    WHERE v.vehicle_id = v_vehicle_id
    FOR UPDATE;

    -- Mevcut pasif model/kategori korunabilir; ancak yeni seçim pasif olamaz
    -- (is_active üzerindeki eşzamanlı UPDATE'e karşı FOR SHARE)
    SELECT vm.is_active, b.is_active
    INTO v_model_active, v_brand_active
    FROM vehicle_models vm
    JOIN brands b ON b.brand_id = vm.brand_id
    WHERE vm.model_id = p_model_id
    FOR SHARE OF vm, b;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Seçilen taşıt modeli katalogda bulunamadı (model_id=%).', p_model_id
            USING ERRCODE = 'P0001';
    END IF;

    IF p_model_id <> v_current_model_id AND (NOT v_brand_active OR NOT v_model_active) THEN
        RAISE EXCEPTION 'Yeni seçim olarak pasif durumdaki marka veya model kullanılamaz.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT vc.is_active
    INTO v_category_active
    FROM vehicle_categories vc
    WHERE vc.category_id = p_category_id
    FOR SHARE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Seçilen taşıt kategorisi bulunamadı (category_id=%).', p_category_id
            USING ERRCODE = 'P0001';
    END IF;

    IF p_category_id <> v_current_category_id AND NOT v_category_active THEN
        RAISE EXCEPTION 'Yeni seçim olarak pasif durumdaki taşıt kategorisi kullanılamaz.'
            USING ERRCODE = 'P0001';
    END IF;

    -- 6. İlçe doğrulaması
    PERFORM 1 FROM districts d WHERE d.district_id = p_district_id FOR KEY SHARE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Seçilen ilçe bulunamadı (district_id=%).', p_district_id
            USING ERRCODE = 'P0001';
    END IF;

    -- 7. Fotoğraf güncellemesi isteniyorsa doğrula ve atomik değiştir (NULL -> FALSE)
    IF COALESCE(p_replace_images, FALSE) THEN
        v_img_count := COALESCE(array_length(p_image_data, 1), 0);
        IF v_img_count < 1 OR v_img_count > 10 THEN
            RAISE EXCEPTION 'İlan en az 1, en fazla 10 fotoğraf içermelidir (verilen=%).', v_img_count
                USING ERRCODE = 'P0001';
        END IF;

        IF COALESCE(array_length(p_image_file_names, 1), 0) <> v_img_count
           OR COALESCE(array_length(p_image_mime_types, 1), 0) <> v_img_count
           OR COALESCE(array_length(p_image_display_orders, 1), 0) <> v_img_count
        THEN
            RAISE EXCEPTION 'Fotoğraf parametre dizilerinin uzunlukları birbiriyle eşit olmalıdır.'
                USING ERRCODE = 'P0001';
        END IF;

        FOR v_i IN 1..v_img_count LOOP
            IF p_image_display_orders[v_i] = 1 THEN
                v_has_cover := TRUE;
            END IF;
        END LOOP;

        IF NOT v_has_cover THEN
            RAISE EXCEPTION 'Fotoğraf güncellemesinde display_order = 1 olan kapak fotoğrafı bulunmalıdır.'
                USING ERRCODE = 'P0001';
        END IF;

        DELETE FROM listing_images WHERE listing_id = p_listing_id;

        FOR v_i IN 1..v_img_count LOOP
            INSERT INTO listing_images (listing_id, image_data, file_name, mime_type, display_order)
            VALUES (
                p_listing_id,
                p_image_data[v_i],
                BTRIM(p_image_file_names[v_i]),
                BTRIM(p_image_mime_types[v_i]),
                p_image_display_orders[v_i]
            );
        END LOOP;
    END IF;

    -- 8. Taşıt güncellemesi
    v_clean_disp := CASE WHEN p_fuel_type = 'Elektrik' THEN NULL ELSE p_engine_displacement_cc END;

    UPDATE vehicles
    SET model_id                = p_model_id,
        category_id             = p_category_id,
        trim_level              = NULLIF(BTRIM(p_trim_level), ''),
        model_year              = p_model_year,
        mileage                 = p_mileage,
        fuel_type               = p_fuel_type,
        transmission            = p_transmission,
        body_type               = p_body_type,
        color                   = p_color,
        vehicle_condition       = p_vehicle_condition,
        engine_displacement_cc  = v_clean_disp,
        engine_power_hp         = p_engine_power_hp,
        drive_type              = NULLIF(BTRIM(p_drive_type), ''),
        has_heavy_damage_record = p_has_heavy_damage_record
    WHERE vehicle_id = v_vehicle_id;

    -- 9. İlan güncellemesi (owner_id, vehicle_id, status, moderation_status, created_at korunur;
    --    trg_listings_updated_at updated_at alanını taşıt/fotoğraf değişiminde de ilerletir)
    UPDATE listings
    SET district_id           = p_district_id,
        title                 = BTRIM(p_title),
        description           = BTRIM(p_description),
        price                 = p_price,
        is_exchange_available = p_is_exchange_available,
        has_warranty          = p_has_warranty
    WHERE listing_id = p_listing_id
    RETURNING updated_at INTO o_updated_at;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 03: sp_delete_listing
-- İlanı (CASCADE ile favori/fotoğraf/moderasyon) ve bağlı taşıtı atomik siler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_delete_listing(
    IN p_actor_user_id INTEGER,
    IN p_listing_id    INTEGER
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_vehicle_id INTEGER;
BEGIN
    SELECT l.vehicle_id
    INTO v_vehicle_id
    FROM listings l
    WHERE l.listing_id = p_listing_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Silinecek ilan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    PERFORM fn_assert_listing_owner(p_actor_user_id, p_listing_id, TRUE);

    -- CASCADE: favorites, listing_images, moderation_history otomatik temizlenir
    DELETE FROM listings WHERE listing_id = p_listing_id;

    -- Sahipsiz taşıt bırakmamak için ilişkili taşıtı sil
    DELETE FROM vehicles WHERE vehicle_id = v_vehicle_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 04: sp_change_listing_status
-- Mevcut C# InMemoryListingStore.ChangeStatus davranışıyla uyumlu olarak
-- yalnızca ilan sahibi kendi ilanının yayın durumunu (Active/Inactive/Sold)
-- değiştirebilir; yönetici moderasyonu ayrı procedure'lerle yönetilir.
-- Aynı durum tekrar seçilirse güvenli no-op uygulanır (sold_at korunur).
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_change_listing_status(
    IN p_actor_user_id INTEGER,
    IN p_listing_id    INTEGER,
    IN p_new_status    VARCHAR(20)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_current_status     VARCHAR(20);
    v_moderation_status  VARCHAR(20);
BEGIN
    IF p_new_status NOT IN ('Active', 'Inactive', 'Sold') THEN
        RAISE EXCEPTION 'Geçersiz ilan durumu: %', COALESCE(p_new_status, 'NULL')
            USING ERRCODE = 'P0001';
    END IF;

    SELECT l.status, l.moderation_status
    INTO v_current_status, v_moderation_status
    FROM listings l
    WHERE l.listing_id = p_listing_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'İlan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    -- Yalnızca ilan sahibi değiştirebilir (p_allow_admin = FALSE)
    PERFORM fn_assert_listing_owner(p_actor_user_id, p_listing_id, FALSE);

    -- No-op: mevcut durum ile aynı ise sold_at veya updated_at değiştirilmez
    IF v_current_status = p_new_status THEN
        RETURN;
    END IF;

    IF v_current_status = 'Sold' THEN
        RAISE EXCEPTION 'Satıldı olarak işaretlenen bir ilanın durumu değiştirilemez.'
            USING ERRCODE = 'P0001';
    END IF;

    IF v_moderation_status = 'Restricted' AND p_new_status = 'Active' THEN
        RAISE EXCEPTION 'Yönetici tarafından kısıtlanmış bir ilan kısıtlama kaldırılmadan yeniden Active yapılamaz.'
            USING ERRCODE = 'P0001';
    END IF;

    UPDATE listings
    SET status  = p_new_status,
        sold_at = CASE WHEN p_new_status = 'Sold' THEN clock_timestamp() ELSE NULL END
    WHERE listing_id = p_listing_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 05: sp_change_user_role
-- Yalnızca aktif Admin çağırabilir; kendi rolünü değiştiremez; son aktif
-- yöneticiyi User yapamaz. Ortak kilit: pg_advisory_xact_lock(740001).
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_change_user_role(
    IN p_admin_user_id  INTEGER,
    IN p_target_user_id INTEGER,
    IN p_new_role       VARCHAR(20)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_current_role   VARCHAR(20);
    v_current_status VARCHAR(20);
    v_other_admins   INTEGER;
BEGIN
    IF p_new_role NOT IN ('User', 'Admin') THEN
        RAISE EXCEPTION 'Geçersiz kullanıcı rolü: %', COALESCE(p_new_role, 'NULL')
            USING ERRCODE = 'P0001';
    END IF;

    -- Ortak son aktif yönetici koruma kilidi (tüm admin mutasyonlarını serileştirir)
    PERFORM pg_advisory_xact_lock(740001);

    PERFORM fn_assert_active_admin(p_admin_user_id);

    IF p_target_user_id = p_admin_user_id THEN
        RAISE EXCEPTION 'Yönetici kendi aktif oturumunun rolünü değiştiremez.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT u.role, u.status
    INTO v_current_role, v_current_status
    FROM users u
    WHERE u.user_id = p_target_user_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Hedef kullanıcı bulunamadı (user_id=%).', p_target_user_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_current_role = p_new_role THEN
        RETURN;
    END IF;

    IF v_current_role = 'Admin' AND v_current_status = 'Active' AND p_new_role = 'User' THEN
        SELECT COUNT(*) INTO v_other_admins
        FROM users u
        WHERE u.user_id <> p_target_user_id
          AND u.role = 'Admin'
          AND u.status = 'Active';

        IF v_other_admins = 0 THEN
            RAISE EXCEPTION 'Sistemdeki son aktif yönetici standart kullanıcıya dönüştürülemez.'
                USING ERRCODE = 'P0001';
        END IF;
    END IF;

    UPDATE users
    SET role = p_new_role
    WHERE user_id = p_target_user_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 06: sp_change_user_status
-- Yalnızca aktif Admin çağırabilir; kendi hesabını pasifleştiremez; son aktif
-- yöneticiyi pasifleştiremez. İlan ve favoriler silinmez veya değiştirilmez.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_change_user_status(
    IN p_admin_user_id  INTEGER,
    IN p_target_user_id INTEGER,
    IN p_new_status     VARCHAR(20)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_current_role   VARCHAR(20);
    v_current_status VARCHAR(20);
    v_other_admins   INTEGER;
BEGIN
    IF p_new_status NOT IN ('Active', 'Inactive') THEN
        RAISE EXCEPTION 'Geçersiz hesap durumu: %', COALESCE(p_new_status, 'NULL')
            USING ERRCODE = 'P0001';
    END IF;

    PERFORM pg_advisory_xact_lock(740001);

    PERFORM fn_assert_active_admin(p_admin_user_id);

    IF p_target_user_id = p_admin_user_id AND p_new_status = 'Inactive' THEN
        RAISE EXCEPTION 'Yönetici kendi aktif hesabını pasifleştiremez.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT u.role, u.status
    INTO v_current_role, v_current_status
    FROM users u
    WHERE u.user_id = p_target_user_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Hedef kullanıcı bulunamadı (user_id=%).', p_target_user_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_current_status = p_new_status THEN
        RETURN;
    END IF;

    IF v_current_role = 'Admin' AND p_new_status = 'Inactive' THEN
        SELECT COUNT(*) INTO v_other_admins
        FROM users u
        WHERE u.user_id <> p_target_user_id
          AND u.role = 'Admin'
          AND u.status = 'Active';

        IF v_other_admins = 0 THEN
            RAISE EXCEPTION 'Sistemdeki son aktif yönetici pasifleştirilemez.'
                USING ERRCODE = 'P0001';
        END IF;
    END IF;

    UPDATE users
    SET status = p_new_status
    WHERE user_id = p_target_user_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 07: sp_restrict_listing
-- İlanı atomik olarak Restricted yapar ve moderation_history'ye Restrict ekler.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_restrict_listing(
    IN  p_admin_user_id INTEGER,
    IN  p_listing_id    INTEGER,
    IN  p_reason        VARCHAR(100),
    IN  p_note          VARCHAR(500),
    OUT o_moderation_id INTEGER
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_status            VARCHAR(20);
    v_moderation_status VARCHAR(20);
    v_clean_reason      VARCHAR(100);
    v_clean_note        VARCHAR(500);
BEGIN
    PERFORM fn_assert_active_admin(p_admin_user_id);

    SELECT l.status, l.moderation_status
    INTO v_status, v_moderation_status
    FROM listings l
    WHERE l.listing_id = p_listing_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'İlan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_status = 'Sold' THEN
        RAISE EXCEPTION 'Satıldı durumundaki ilanlara yönetici kısıtlaması uygulanamaz.'
            USING ERRCODE = 'P0001';
    END IF;

    IF v_moderation_status = 'Restricted' THEN
        RAISE EXCEPTION 'Bu ilan zaten yönetici kısıtlamasına sahip (mükerrer Restrict engellendi).'
            USING ERRCODE = 'P0001';
    END IF;

    v_clean_reason := NULLIF(BTRIM(p_reason), '');
    v_clean_note   := NULLIF(BTRIM(p_note), '');

    IF v_clean_reason IS NULL THEN
        RAISE EXCEPTION 'Moderasyon nedeni zorunludur.'
            USING ERRCODE = 'P0001';
    END IF;

    IF v_clean_reason = 'Diğer' AND v_clean_note IS NULL THEN
        RAISE EXCEPTION 'Diğer nedeni seçildiğinde moderasyon açıklaması zorunludur.'
            USING ERRCODE = 'P0001';
    END IF;

    UPDATE listings
    SET moderation_status = 'Restricted'
    WHERE listing_id = p_listing_id;

    INSERT INTO moderation_history (listing_id, admin_id, action_type, reason, note)
    VALUES (p_listing_id, p_admin_user_id, 'Restrict', v_clean_reason, v_clean_note)
    RETURNING moderation_id INTO o_moderation_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 08: sp_remove_listing_restriction
-- Kısıtlı ilanı Unrestricted yapar ve moderation_history'ye RemoveRestriction ekler.
-- İlanın Active/Inactive/Sold durumu korunur; önceki Restrict kayıtları silinmez.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_remove_listing_restriction(
    IN  p_admin_user_id INTEGER,
    IN  p_listing_id    INTEGER,
    IN  p_note          VARCHAR(500),
    OUT o_moderation_id INTEGER
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_moderation_status VARCHAR(20);
    v_clean_note        VARCHAR(500);
BEGIN
    PERFORM fn_assert_active_admin(p_admin_user_id);

    SELECT l.moderation_status
    INTO v_moderation_status
    FROM listings l
    WHERE l.listing_id = p_listing_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'İlan bulunamadı (listing_id=%).', p_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_moderation_status <> 'Restricted' THEN
        RAISE EXCEPTION 'Bu ilanda aktif bir yönetici kısıtlaması bulunmamaktadır.'
            USING ERRCODE = 'P0001';
    END IF;

    v_clean_note := NULLIF(BTRIM(p_note), '');

    UPDATE listings
    SET moderation_status = 'Unrestricted'
    WHERE listing_id = p_listing_id;

    INSERT INTO moderation_history (listing_id, admin_id, action_type, reason, note)
    VALUES (p_listing_id, p_admin_user_id, 'RemoveRestriction', NULL, v_clean_note)
    RETURNING moderation_id INTO o_moderation_id;
END;
$$;

-- -----------------------------------------------------------------------------
-- SP 09: sp_delete_user
-- Güvenli kullanıcı silme: kendi/son aktif admin/ilan sahibi/moderasyon geçmişi
-- kontrolleri + ortak yönetici koruma kilidi; favoriler CASCADE ile temizlenir.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_delete_user(
    IN p_admin_user_id  INTEGER,
    IN p_target_user_id INTEGER
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_target_role   VARCHAR(20);
    v_target_status VARCHAR(20);
    v_other_admins  INTEGER;
BEGIN
    PERFORM pg_advisory_xact_lock(740001);

    PERFORM fn_assert_active_admin(p_admin_user_id);

    IF p_target_user_id = p_admin_user_id THEN
        RAISE EXCEPTION 'Mevcut yönetici kendi hesabını silemez.'
            USING ERRCODE = 'P0001';
    END IF;

    SELECT u.role, u.status
    INTO v_target_role, v_target_status
    FROM users u
    WHERE u.user_id = p_target_user_id
    FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Silinecek kullanıcı bulunamadı (user_id=%).', p_target_user_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_target_role = 'Admin' AND v_target_status = 'Active' THEN
        SELECT COUNT(*) INTO v_other_admins
        FROM users u
        WHERE u.user_id <> p_target_user_id
          AND u.role = 'Admin'
          AND u.status = 'Active';

        IF v_other_admins = 0 THEN
            RAISE EXCEPTION 'Sistemdeki son aktif yönetici silinemez.'
                USING ERRCODE = 'P0001';
        END IF;
    END IF;

    -- FK RESTRICT korumaları: listings.owner_id ve moderation_history.admin_id varsa 23001 fırlar;
    -- favoriler ON DELETE CASCADE ile otomatik temizlenir.
    DELETE FROM users WHERE user_id = p_target_user_id;
END;
$$;

COMMIT;
