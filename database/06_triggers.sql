-- =============================================================================
-- GAZİDEN — FAZ 5: Trigger Fonksiyonları ve Constraint Trigger'lar (06_triggers.sql)
-- =============================================================================
-- Amaç      : Otomatik updated_at, ilan durum geçişi koruması, dinamik model
--             yılı kontrolü, katalog marka taşıma koruması, son aktif yönetici
--             koruması ve ertelenebilir (DEFERRABLE INITIALLY DEFERRED)
--             fotoğraf, araç-ilan 1:1 ve moderasyon tutarlılığı trigger'ları.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/06_triggers.sql
-- Ortak Kilit: pg_advisory_xact_lock(740001) (05_procedures.sql ile aynı anahtar)
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- 1. OTOMATİK updated_at YÖNETİMİ (clock_timestamp + created_at koruması)
-- Not: CURRENT_TIMESTAMP/statement_timestamp() aynı transaction içinde sabit
--      kaldığından optimistic concurrency için clock_timestamp() ve en az
--      +1 mikrosaniye monotonik ilerleme uygulanır.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    -- İlk oluşturulma tarihi normal güncellemelerde değiştirilemez
    NEW.created_at := OLD.created_at;

    -- Monotonik ilerleyen gerçek saat damgası
    NEW.updated_at := GREATEST(
        clock_timestamp(),
        COALESCE(OLD.updated_at + INTERVAL '1 microsecond', clock_timestamp())
    );

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_users_updated_at ON users;
CREATE TRIGGER trg_users_updated_at
    BEFORE UPDATE ON users
    FOR EACH ROW
    EXECUTE FUNCTION fn_set_updated_at();

DROP TRIGGER IF EXISTS trg_brands_updated_at ON brands;
CREATE TRIGGER trg_brands_updated_at
    BEFORE UPDATE ON brands
    FOR EACH ROW
    EXECUTE FUNCTION fn_set_updated_at();

DROP TRIGGER IF EXISTS trg_models_updated_at ON vehicle_models;
CREATE TRIGGER trg_models_updated_at
    BEFORE UPDATE ON vehicle_models
    FOR EACH ROW
    EXECUTE FUNCTION fn_set_updated_at();

DROP TRIGGER IF EXISTS trg_vehicles_updated_at ON vehicles;
CREATE TRIGGER trg_vehicles_updated_at
    BEFORE UPDATE ON vehicles
    FOR EACH ROW
    EXECUTE FUNCTION fn_set_updated_at();

DROP TRIGGER IF EXISTS trg_listings_updated_at ON listings;
CREATE TRIGGER trg_listings_updated_at
    BEFORE UPDATE ON listings
    FOR EACH ROW
    EXECUTE FUNCTION fn_set_updated_at();

-- =============================================================================
-- 2. İLAN DURUM GEÇİŞİ, DEĞİŞMEZ ALAN VE sold_at KORUMASI
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_guard_listing_status_transition()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    -- İlan sahibi ve bağlı taşıt güncelleme yoluyla değiştirilemez
    IF NEW.owner_id IS DISTINCT FROM OLD.owner_id THEN
        RAISE EXCEPTION 'İlan sahibi (owner_id) güncelleme ile değiştirilemez.'
            USING ERRCODE = 'P0001';
    END IF;

    IF NEW.vehicle_id IS DISTINCT FROM OLD.vehicle_id THEN
        RAISE EXCEPTION 'İlana bağlı taşıt (vehicle_id) güncelleme ile değiştirilemez.'
            USING ERRCODE = 'P0001';
    END IF;

    -- Sold durumu terminaldir
    IF OLD.status = 'Sold' AND NEW.status <> 'Sold' THEN
        RAISE EXCEPTION 'Satıldı (Sold) durumundaki ilan tekrar % durumuna geçirilemez.', NEW.status
            USING ERRCODE = 'P0001';
    END IF;

    -- Kısıtlanmış Inactive ilan Active yapılamaz
    IF OLD.status = 'Inactive' AND NEW.status = 'Active' AND NEW.moderation_status = 'Restricted' THEN
        RAISE EXCEPTION 'Yönetici tarafından kısıtlanmış (Restricted) ilan Active durumuna geçirilemez.'
            USING ERRCODE = 'P0001';
    END IF;

    -- sold_at otomatik ve tutarlı yönetimi
    IF NEW.status = 'Sold' THEN
        IF OLD.status = 'Sold' THEN
            NEW.sold_at := OLD.sold_at;
        ELSE
            NEW.sold_at := COALESCE(NEW.sold_at, clock_timestamp());
        END IF;
    ELSE
        NEW.sold_at := NULL;
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_listing_status_transition ON listings;
CREATE TRIGGER trg_listing_status_transition
    BEFORE UPDATE ON listings
    FOR EACH ROW
    EXECUTE FUNCTION fn_guard_listing_status_transition();

-- =============================================================================
-- 3. DİNAMİK TAŞIT MODEL YILI KONTROLÜ (1950 .. güncel yıl)
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_validate_vehicle_model_year()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_current_year SMALLINT;
BEGIN
    v_current_year := EXTRACT(YEAR FROM CURRENT_DATE)::SMALLINT;

    IF NEW.model_year < 1950 OR NEW.model_year > v_current_year THEN
        RAISE EXCEPTION 'Model yılı 1950 ile % (güncel yıl) arasında olmalıdır (verilen=%).',
            v_current_year, NEW.model_year
            USING ERRCODE = 'P0001';
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_vehicle_model_year ON vehicles;
CREATE TRIGGER trg_vehicle_model_year
    BEFORE INSERT OR UPDATE OF model_year ON vehicles
    FOR EACH ROW
    EXECUTE FUNCTION fn_validate_vehicle_model_year();

-- =============================================================================
-- 4. KULLANILMIŞ MODELİN BAŞKA MARKAYA TAŞINMASININ ENGELLENMESİ
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_guard_vehicle_model_brand_change()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF NEW.brand_id IS DISTINCT FROM OLD.brand_id THEN
        IF EXISTS (SELECT 1 FROM vehicles v WHERE v.model_id = OLD.model_id) THEN
            RAISE EXCEPTION 'Mevcut taşıt/ilan kayıtlarında kullanılan modelin markası değiştirilemez (model_id=%).', OLD.model_id
                USING ERRCODE = 'P0001';
        END IF;
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_vehicle_model_brand_change_guard ON vehicle_models;
CREATE TRIGGER trg_vehicle_model_brand_change_guard
    BEFORE UPDATE OF brand_id ON vehicle_models
    FOR EACH ROW
    EXECUTE FUNCTION fn_guard_vehicle_model_brand_change();

-- =============================================================================
-- 5. SON AKTİF YÖNETİCİ KORUMASI (Doğrudan SQL UPDATE/DELETE dahil)
-- Deadlock Önleme: BEFORE ... FOR EACH STATEMENT trigger'ı, PostgreSQL herhangi
-- bir users satırını kilitlemeden ÖNCE pg_advisory_xact_lock(740001) kilidini
-- alır. Böylece hem Procedure'ler hem doğrudan SQL UPDATE/DELETE ifadeleri
-- aynı kilit sırasını izler: advisory_lock(740001) -> users satır kilidi.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_acquire_admin_guard_lock()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    PERFORM pg_advisory_xact_lock(740001);
    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_users_admin_lock_stmt ON users;
CREATE TRIGGER trg_users_admin_lock_stmt
    BEFORE UPDATE OF role, status OR DELETE ON users
    FOR EACH STATEMENT
    EXECUTE FUNCTION fn_acquire_admin_guard_lock();

CREATE OR REPLACE FUNCTION fn_guard_last_active_admin()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_other_admins INTEGER;
BEGIN
    IF OLD.role = 'Admin' AND OLD.status = 'Active' THEN
        IF TG_OP = 'DELETE' OR NEW.role <> 'Admin' OR NEW.status <> 'Active' THEN
            SELECT COUNT(*) INTO v_other_admins
            FROM users u
            WHERE u.user_id <> OLD.user_id
              AND u.role = 'Admin'
              AND u.status = 'Active';

            IF v_other_admins = 0 THEN
                RAISE EXCEPTION 'Sistemdeki son aktif yönetici silinemez, pasifleştirilemez veya standart kullanıcıya dönüştürülemez.'
                    USING ERRCODE = 'P0001';
            END IF;
        END IF;
    END IF;

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_users_last_active_admin_guard ON users;
CREATE TRIGGER trg_users_last_active_admin_guard
    BEFORE UPDATE OF role, status OR DELETE ON users
    FOR EACH ROW
    EXECUTE FUNCTION fn_guard_last_active_admin();

-- =============================================================================
-- 6. FOTOĞRAF SAYISI (1-10) VE KAPAK FOTOĞRAFI (display_order = 1) BÜTÜNLÜĞÜ
-- Eşzamanlı fotoğraf silme koruması: BEFORE DELETE/UPDATE satır kilidi +
-- DEFERRABLE INITIALLY DEFERRED constraint trigger.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_lock_parent_listing_on_image_change()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF TG_OP = 'UPDATE' AND NEW.listing_id IS DISTINCT FROM OLD.listing_id THEN
        RAISE EXCEPTION 'Bir fotoğraf başka bir ilana taşınamaz (image_id=%).', OLD.image_id
            USING ERRCODE = 'P0001';
    END IF;

    -- Eşzamanlı fotoğraf silme/güncelleme işlemlerini aynı ilan üzerinde serileştir
    PERFORM 1 FROM listings l WHERE l.listing_id = OLD.listing_id FOR UPDATE;

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_listing_images_lock_parent ON listing_images;
CREATE TRIGGER trg_listing_images_lock_parent
    BEFORE UPDATE OR DELETE ON listing_images
    FOR EACH ROW
    EXECUTE FUNCTION fn_lock_parent_listing_on_image_change();

CREATE OR REPLACE FUNCTION fn_check_listing_images_integrity()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_listing_id INTEGER;
    v_img_count  INTEGER;
    v_has_cover  BOOLEAN;
BEGIN
    IF TG_TABLE_NAME = 'listings' THEN
        v_listing_id := NEW.listing_id;
    ELSIF TG_OP = 'DELETE' THEN
        v_listing_id := OLD.listing_id;
    ELSE
        v_listing_id := NEW.listing_id;
    END IF;

    -- İlan CASCADE ile silinmişse artık mevcut değildir; hata verme
    IF NOT EXISTS (SELECT 1 FROM listings l WHERE l.listing_id = v_listing_id) THEN
        RETURN NULL;
    END IF;

    SELECT
        COUNT(*),
        COALESCE(BOOL_OR(li.display_order = 1), FALSE)
    INTO v_img_count, v_has_cover
    FROM listing_images li
    WHERE li.listing_id = v_listing_id;

    IF v_img_count < 1 OR v_img_count > 10 THEN
        RAISE EXCEPTION 'Her ilan transaction sonunda en az 1, en fazla 10 fotoğrafa sahip olmalıdır (listing_id=%, mevcut=%).',
            v_listing_id, v_img_count
            USING ERRCODE = 'P0001';
    END IF;

    IF NOT v_has_cover THEN
        RAISE EXCEPTION 'Her ilanın display_order = 1 olan bir kapak fotoğrafı bulunmalıdır (listing_id=%).',
            v_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_listing_images_integrity ON listing_images;
CREATE CONSTRAINT TRIGGER trg_listing_images_integrity
    AFTER INSERT OR UPDATE OR DELETE ON listing_images
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_listing_images_integrity();

DROP TRIGGER IF EXISTS trg_listings_require_images ON listings;
CREATE CONSTRAINT TRIGGER trg_listings_require_images
    AFTER INSERT ON listings
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_listing_images_integrity();

-- =============================================================================
-- 7. ARAÇ–İLAN 1:1 YAŞAM DÖNGÜSÜ BÜTÜNLÜĞÜ (Sahipsiz vehicle engeli)
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_check_vehicle_has_listing()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_vehicle_id INTEGER;
BEGIN
    IF TG_TABLE_NAME = 'vehicles' THEN
        v_vehicle_id := NEW.vehicle_id;
    ELSE
        v_vehicle_id := OLD.vehicle_id;
    END IF;

    -- Taşıt da aynı transaction içinde silinmişse sorun yok
    IF NOT EXISTS (SELECT 1 FROM vehicles v WHERE v.vehicle_id = v_vehicle_id) THEN
        RETURN NULL;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM listings l WHERE l.vehicle_id = v_vehicle_id) THEN
        RAISE EXCEPTION 'Transaction sonunda ilansız (sahipsiz) taşıt kaydı bırakılamaz (vehicle_id=%).',
            v_vehicle_id
            USING ERRCODE = 'P0001';
    END IF;

    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_vehicle_require_listing ON vehicles;
CREATE CONSTRAINT TRIGGER trg_vehicle_require_listing
    AFTER INSERT ON vehicles
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_vehicle_has_listing();

DROP TRIGGER IF EXISTS trg_listing_delete_require_vehicle_cleanup ON listings;
CREATE CONSTRAINT TRIGGER trg_listing_delete_require_vehicle_cleanup
    AFTER DELETE OR UPDATE OF vehicle_id ON listings
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_vehicle_has_listing();

-- =============================================================================
-- 8. MODERASYON GEÇMİŞİ VE GÜNCEL MODERASYON DURUMU TUTARLILIĞI
-- Not: Sıra kontrolü AFTER INSERT (anlık, ertelenmemiş) trigger'ında yapılır;
--      böylece tablo CHECK kısıtları (23514) önce değerlendirilir ve Faz 4
--      regresyon testleri (6.3a, 6.3b) beklenen 23514 kodunu alır.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_guard_moderation_history_dml()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    -- Moderasyon geçmişi değiştirilemez (immutable audit log)
    IF TG_OP = 'UPDATE' THEN
        RAISE EXCEPTION 'Moderasyon geçmişi kayıtları güncellenemez (moderation_id=%).', OLD.moderation_id
            USING ERRCODE = 'P0001';
    END IF;

    -- İlan hâlâ mevcutsa moderasyon geçmişi doğrudan silinemez (yalnızca ilan CASCADE silmesinde izin verilir)
    IF TG_OP = 'DELETE' THEN
        IF EXISTS (SELECT 1 FROM listings l WHERE l.listing_id = OLD.listing_id) THEN
            RAISE EXCEPTION 'Mevcut bir ilana ait moderasyon geçmişi kaydı doğrudan silinemez (moderation_id=%).', OLD.moderation_id
                USING ERRCODE = 'P0001';
        END IF;
        RETURN OLD;
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_moderation_history_dml_guard ON moderation_history;
CREATE TRIGGER trg_moderation_history_dml_guard
    BEFORE UPDATE OR DELETE ON moderation_history
    FOR EACH ROW
    EXECUTE FUNCTION fn_guard_moderation_history_dml();

CREATE OR REPLACE FUNCTION fn_guard_moderation_history_sequence()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_last_action VARCHAR(20);
BEGIN
    -- İlan satırını kilitle ve kronolojik sıra kuralını denetle
    PERFORM 1 FROM listings l WHERE l.listing_id = NEW.listing_id FOR UPDATE;

    SELECT mh.action_type
    INTO v_last_action
    FROM moderation_history mh
    WHERE mh.listing_id = NEW.listing_id
      AND mh.moderation_id <> NEW.moderation_id
    ORDER BY mh.created_at DESC, mh.moderation_id DESC
    LIMIT 1;

    IF v_last_action IS NULL AND NEW.action_type = 'RemoveRestriction' THEN
        RAISE EXCEPTION 'İlk moderasyon işlemi RemoveRestriction olamaz (listing_id=%).', NEW.listing_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_last_action = 'Restrict' AND NEW.action_type = 'Restrict' THEN
        RAISE EXCEPTION 'Ardışık iki Restrict moderasyon kaydı oluşturulamaz (listing_id=%).', NEW.listing_id
            USING ERRCODE = 'P0001';
    END IF;

    IF v_last_action = 'RemoveRestriction' AND NEW.action_type = 'RemoveRestriction' THEN
        RAISE EXCEPTION 'Ardışık iki RemoveRestriction moderasyon kaydı oluşturulamaz (listing_id=%).', NEW.listing_id
            USING ERRCODE = 'P0001';
    END IF;

    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_moderation_history_sequence_guard ON moderation_history;
CREATE TRIGGER trg_moderation_history_sequence_guard
    AFTER INSERT ON moderation_history
    FOR EACH ROW
    EXECUTE FUNCTION fn_guard_moderation_history_sequence();

CREATE OR REPLACE FUNCTION fn_check_moderation_status_sync()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    v_listing_id      INTEGER;
    v_current_status  VARCHAR(20);
    v_last_action     VARCHAR(20);
    v_expected_status VARCHAR(20);
BEGIN
    v_listing_id := NEW.listing_id;

    SELECT l.moderation_status
    INTO v_current_status
    FROM listings l
    WHERE l.listing_id = v_listing_id;

    IF NOT FOUND THEN
        RETURN NULL;
    END IF;

    SELECT mh.action_type
    INTO v_last_action
    FROM moderation_history mh
    WHERE mh.listing_id = v_listing_id
    ORDER BY mh.created_at DESC, mh.moderation_id DESC
    LIMIT 1;

    v_expected_status := CASE
        WHEN v_last_action = 'Restrict' THEN 'Restricted'
        ELSE 'Unrestricted'
    END;

    IF v_current_status <> v_expected_status THEN
        RAISE EXCEPTION 'listings.moderation_status (%) ile moderation_history son işlemi (%) tutarsız (listing_id=%).',
            v_current_status, COALESCE(v_last_action, 'YOK'), v_listing_id
            USING ERRCODE = 'P0001';
    END IF;

    RETURN NULL;
END;
$$;

DROP TRIGGER IF EXISTS trg_moderation_sync_on_history ON moderation_history;
CREATE CONSTRAINT TRIGGER trg_moderation_sync_on_history
    AFTER INSERT ON moderation_history
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_moderation_status_sync();

DROP TRIGGER IF EXISTS trg_moderation_sync_on_listings ON listings;
CREATE CONSTRAINT TRIGGER trg_moderation_sync_on_listings
    AFTER INSERT OR UPDATE OF moderation_status ON listings
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW
    EXECUTE FUNCTION fn_check_moderation_status_sync();

COMMIT;
