-- =============================================================================
-- GAZİDEN — FAZ 6.2: Minimum Yetkili Uygulama Rolü Kurulumu (01_application_role.sql)
-- =============================================================================
-- Amaç      : Masaüstü uygulamasının 'postgres' superuser hesabı yerine en az
--             yetkili 'gaziden_app' rolüyle gaziden_db'ye bağlanması.
--
-- GÜVENLİK VE POSTGRESQL 18 YETKİ NOTLARI:
--   1. Bu dosyada PAROLA YER ALMAZ. Rol oluşturulduktan sonra parolayı psql
--      isteminde etkileşimli olarak (\password gaziden_app) atayın.
--   2. Mevcut gaziden_app rolü varsa güvenlik bayrakları (SUPERUSER, CREATEDB,
--      CREATEROLE, REPLICATION, BYPASSRLS) ve beklenmeyen rol üyelikleri denetlenir;
--      güvensiz bir rol tespit edilirse işlem durdurulur (parola değiştirilmez).
--   3. PostgreSQL 18 kurallarına göre SELECT ... FOR SHARE / FOR KEY SHARE /
--      FOR UPDATE işlemleri ilgili tablonun en az bir kolonunda UPDATE yetkisi
--      gerektirir. Bu nedenle sp_create_listing ve sp_update_listing içinde
--      kilitlenen vehicle_categories (FOR SHARE) ve districts (FOR KEY SHARE)
--      tablolarına yalnızca en dar kolon seviyesinde UPDATE yetkisi verilir:
--        - vehicle_categories: UPDATE (is_active)
--        - districts         : UPDATE (name)
--      Not: Kolon seviyesinde UPDATE yetkisi ilgili kolonda gerçek UPDATE
--      yapılmasına da teknik olarak izin verir; INSERT/DELETE ve diğer kolonlar
--      kapalıdır. cities tablosu kilitlenmediği için salt SELECT kalır.
--   4. PUBLIC REVOKE ifadeleri yalnızca Gaziden nesneleriyle sınırlıdır;
--      public şemasındaki projeyle ilgisiz olası nesnelere dokunulmaz.
--      Gelecekte eklenecek nesnelerin varsayılan izinleri etkilenmez
--      (gerekirse ileride ALTER DEFAULT PRIVILEGES ayrıca değerlendirilir).
--   5. Masaüstü uygulaması doğrudan PostgreSQL'e bağlandığından gaziden_app
--      son kullanıcı yetkilendirme sınırı değildir; yalnızca DDL/superuser
--      yetkilerini kısıtlar.
--   6. Mevcut postgres yönetici hesabının yetkilerine dokunulmaz; SECURITY DEFINER
--      dönüşümü yapılmaz.
--
-- ÇALIŞTIRMA (Kullanıcı tarafından manuel, postgres olarak):
--   psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/setup/01_application_role.sql
--   psql -h localhost -p 5432 -U postgres -d gaziden_db -c "\password gaziden_app"
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- 1. ROL OLUŞTURMA VE MEVCUT ROL GÜVENLİK DOĞRULAMASI (Tekrar Çalıştırılabilirlik)
-- =============================================================================
DO $$
DECLARE
    v_role            RECORD;
    v_membership_cnt  INTEGER;
BEGIN
    SELECT rolname, rolsuper, rolcreatedb, rolcreaterole, rolreplication, rolbypassrls, rolinherit, rolcanlogin
    INTO v_role
    FROM pg_roles
    WHERE rolname = 'gaziden_app';

    IF NOT FOUND THEN
        CREATE ROLE gaziden_app
            LOGIN
            NOSUPERUSER
            NOCREATEDB
            NOCREATEROLE
            NOINHERIT
            NOREPLICATION
            NOBYPASSRLS;
    ELSE
        IF v_role.rolsuper OR v_role.rolcreatedb OR v_role.rolcreaterole
           OR v_role.rolreplication OR v_role.rolbypassrls
        THEN
            RAISE EXCEPTION 'GÜVENLİK HATASI: Mevcut gaziden_app rolü yasaklı üst yetkiler (SUPERUSER/CREATEDB/CREATEROLE/REPLICATION/BYPASSRLS) taşıyor. Lütfen rolü manuel olarak gözden geçirin.';
        END IF;

        IF NOT v_role.rolcanlogin THEN
            RAISE EXCEPTION 'YAPILANDIRMA HATASI: Mevcut gaziden_app rolü LOGIN yetkisine sahip değil.';
        END IF;

        IF v_role.rolinherit THEN
            RAISE EXCEPTION 'GÜVENLİK HATASI: Mevcut gaziden_app rolü INHERIT özelliğine sahip. NOINHERIT beklenmektedir.';
        END IF;

        SELECT COUNT(*) INTO v_membership_cnt
        FROM pg_auth_members m
        JOIN pg_roles member_r ON member_r.oid = m.member
        WHERE member_r.rolname = 'gaziden_app';

        IF v_membership_cnt > 0 THEN
            RAISE EXCEPTION 'GÜVENLİK HATASI: Mevcut gaziden_app rolünün % adet beklenmeyen rol üyeliği bulunuyor.', v_membership_cnt;
        END IF;
    END IF;
END $$;

-- =============================================================================
-- 2. VERİTABANI VE ŞEMA ERİŞİM YETKİLERİ
-- Gerekçe: PUBLIC üzerinden gelen CONNECT ve TEMPORARY izinleri kapatılarak
-- yalnızca açıkça yetkilendirilen gaziden_app rolüne CONNECT verilir.
-- Uygulama geçici tablo oluşturmadığından TEMPORARY yetkisi verilmez.
-- =============================================================================
REVOKE CONNECT, TEMPORARY ON DATABASE gaziden_db FROM PUBLIC;
GRANT CONNECT ON DATABASE gaziden_db TO gaziden_app;

REVOKE CREATE ON SCHEMA public FROM PUBLIC;
REVOKE CREATE ON SCHEMA public FROM gaziden_app;
GRANT USAGE ON SCHEMA public TO gaziden_app;

-- =============================================================================
-- 3. TABLO VE KOLON DÜZEYİNDE MİNİMUM YETKİLER (TRUNCATE, REFERENCES, TRIGGER YOK)
-- =============================================================================

-- users: kayıt, profil/rol/durum güncelleme, sp_delete_user, FOR SHARE / FOR UPDATE
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.users TO gaziden_app;

-- brands ve vehicle_models: yönetici katalog CRUD + FOR SHARE kilidi
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.brands TO gaziden_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.vehicle_models TO gaziden_app;

-- vehicle_categories: salt okunur referans + sp_create/update_listing FOR SHARE kilidi için kolon-düzeyi UPDATE(is_active)
GRANT SELECT ON TABLE public.vehicle_categories TO gaziden_app;
GRANT UPDATE (is_active) ON TABLE public.vehicle_categories TO gaziden_app;

-- cities: hiçbir sorguda satır kilidi alınmadığından yalnızca SELECT
GRANT SELECT ON TABLE public.cities TO gaziden_app;

-- districts: salt okunur referans + sp_create/update_listing FOR KEY SHARE kilidi için kolon-düzeyi UPDATE(name)
GRANT SELECT ON TABLE public.districts TO gaziden_app;
GRANT UPDATE (name) ON TABLE public.districts TO gaziden_app;

-- vehicles, listings, listing_images: sp_create/update/delete/status/moderation işlemleri
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.vehicles TO gaziden_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.listings TO gaziden_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE public.listing_images TO gaziden_app;

-- favorites: favori ekleme/çıkarma ve CASCADE silme (UPDATE gerekmez)
GRANT SELECT, INSERT, DELETE ON TABLE public.favorites TO gaziden_app;

-- moderation_history: yalnızca ekleme, okuma ve ilan CASCADE silmesi (UPDATE BİLİNÇLİ OLARAK VERİLMEZ)
GRANT SELECT, INSERT, DELETE ON TABLE public.moderation_history TO gaziden_app;

-- =============================================================================
-- 4. IDENTITY SEQUENCE YETKİLERİ (Yalnızca INSERT yapılan 7 kimlik tablosu)
-- =============================================================================
GRANT USAGE, SELECT ON SEQUENCE public.users_user_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.brands_brand_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.vehicle_models_model_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.vehicles_vehicle_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.listings_listing_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.listing_images_image_id_seq TO gaziden_app;
GRANT USAGE, SELECT ON SEQUENCE public.moderation_history_moderation_id_seq TO gaziden_app;

-- =============================================================================
-- 5. 6 VIEW ÜZERİNDE SALT OKUNUR SELECT YETKİSİ
-- =============================================================================
GRANT SELECT ON TABLE public.vw_visible_listings TO gaziden_app;
GRANT SELECT ON TABLE public.vw_listing_details TO gaziden_app;
GRANT SELECT ON TABLE public.vw_user_listing_statistics TO gaziden_app;
GRANT SELECT ON TABLE public.vw_brand_statistics TO gaziden_app;
GRANT SELECT ON TABLE public.vw_listing_favorite_counts TO gaziden_app;
GRANT SELECT ON TABLE public.vw_restricted_listings TO gaziden_app;

-- =============================================================================
-- 6. 9 STORED PROCEDURE — PUBLIC REVOKE + gaziden_app GRANT EXECUTE
-- Not: PostgreSQL'de prosedür kimlik imzası yalnızca IN/INOUT parametrelerini
--      içerir; OUT parametreleri (o_listing_id, o_vehicle_id, o_updated_at,
--      o_moderation_id) kimlik imzasında yer almaz.
-- =============================================================================

-- sp_create_listing (25 IN parametresi; 2 OUT parametresi imzada yer almaz)
REVOKE EXECUTE ON PROCEDURE public.sp_create_listing(
    INTEGER, INTEGER, INTEGER, INTEGER, VARCHAR, SMALLINT, INTEGER,
    VARCHAR, VARCHAR, VARCHAR, VARCHAR, VARCHAR, INTEGER, INTEGER, VARCHAR, BOOLEAN,
    VARCHAR, TEXT, NUMERIC, BOOLEAN, BOOLEAN, BYTEA[], VARCHAR[], VARCHAR[], SMALLINT[]
) FROM PUBLIC;
GRANT EXECUTE ON PROCEDURE public.sp_create_listing(
    INTEGER, INTEGER, INTEGER, INTEGER, VARCHAR, SMALLINT, INTEGER,
    VARCHAR, VARCHAR, VARCHAR, VARCHAR, VARCHAR, INTEGER, INTEGER, VARCHAR, BOOLEAN,
    VARCHAR, TEXT, NUMERIC, BOOLEAN, BOOLEAN, BYTEA[], VARCHAR[], VARCHAR[], SMALLINT[]
) TO gaziden_app;

-- sp_update_listing (29 IN parametresi; 1 OUT parametresi imzada yer almaz)
REVOKE EXECUTE ON PROCEDURE public.sp_update_listing(
    INTEGER, INTEGER, TIMESTAMPTZ, INTEGER, INTEGER, INTEGER, VARCHAR, SMALLINT, INTEGER,
    VARCHAR, VARCHAR, VARCHAR, VARCHAR, VARCHAR, INTEGER, INTEGER, VARCHAR, BOOLEAN,
    VARCHAR, TEXT, NUMERIC, BOOLEAN, BOOLEAN, BOOLEAN, BYTEA[], VARCHAR[], VARCHAR[], SMALLINT[],
    BOOLEAN
) FROM PUBLIC;
GRANT EXECUTE ON PROCEDURE public.sp_update_listing(
    INTEGER, INTEGER, TIMESTAMPTZ, INTEGER, INTEGER, INTEGER, VARCHAR, SMALLINT, INTEGER,
    VARCHAR, VARCHAR, VARCHAR, VARCHAR, VARCHAR, INTEGER, INTEGER, VARCHAR, BOOLEAN,
    VARCHAR, TEXT, NUMERIC, BOOLEAN, BOOLEAN, BOOLEAN, BYTEA[], VARCHAR[], VARCHAR[], SMALLINT[],
    BOOLEAN
) TO gaziden_app;

REVOKE EXECUTE ON PROCEDURE public.sp_delete_listing(INTEGER, INTEGER) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_delete_listing(INTEGER, INTEGER) TO gaziden_app;

REVOKE EXECUTE ON PROCEDURE public.sp_change_listing_status(INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_change_listing_status(INTEGER, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON PROCEDURE public.sp_change_user_role(INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_change_user_role(INTEGER, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON PROCEDURE public.sp_change_user_status(INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_change_user_status(INTEGER, INTEGER, VARCHAR) TO gaziden_app;

-- sp_restrict_listing (4 IN parametresi; 1 OUT parametresi imzada yer almaz)
REVOKE EXECUTE ON PROCEDURE public.sp_restrict_listing(INTEGER, INTEGER, VARCHAR, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_restrict_listing(INTEGER, INTEGER, VARCHAR, VARCHAR) TO gaziden_app;

-- sp_remove_listing_restriction (3 IN parametresi; 1 OUT parametresi imzada yer almaz)
REVOKE EXECUTE ON PROCEDURE public.sp_remove_listing_restriction(INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_remove_listing_restriction(INTEGER, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON PROCEDURE public.sp_delete_user(INTEGER, INTEGER) FROM PUBLIC;
GRANT  EXECUTE ON PROCEDURE public.sp_delete_user(INTEGER, INTEGER) TO gaziden_app;

-- =============================================================================
-- 7. YARDIMCI VE 15 RAPOR FONKSİYONU — PUBLIC REVOKE + gaziden_app GRANT EXECUTE
-- =============================================================================
REVOKE EXECUTE ON FUNCTION public.fn_assert_active_user(INTEGER) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_assert_active_user(INTEGER) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_assert_active_admin(INTEGER) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_assert_active_admin(INTEGER) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_assert_listing_owner(INTEGER, INTEGER, BOOLEAN) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_assert_listing_owner(INTEGER, INTEGER, BOOLEAN) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_matches_scope(VARCHAR, VARCHAR, VARCHAR, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_matches_scope(VARCHAR, VARCHAR, VARCHAR, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listing_status_distribution() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listing_status_distribution() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listings_by_city(VARCHAR, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listings_by_city(VARCHAR, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listings_by_fuel_type(VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listings_by_fuel_type(VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listings_by_date_range(DATE, DATE, INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listings_by_date_range(DATE, DATE, INTEGER, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_user_listing_counts(INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_user_listing_counts(INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_top_listing_users(INTEGER) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_top_listing_users(INTEGER) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_user_role_status() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_user_role_status() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_brand_listing_counts(INTEGER, BOOLEAN, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_brand_listing_counts(INTEGER, BOOLEAN, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_brand_model_average_price(INTEGER, INTEGER, SMALLINT, SMALLINT, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_brand_model_average_price(INTEGER, INTEGER, SMALLINT, SMALLINT, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listings_by_price_range(NUMERIC, NUMERIC, INTEGER, INTEGER, VARCHAR, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listings_by_price_range(NUMERIC, NUMERIC, INTEGER, INTEGER, VARCHAR, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_above_average_price(INTEGER, INTEGER, VARCHAR, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_above_average_price(INTEGER, INTEGER, VARCHAR, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_price_by_model_year(SMALLINT, SMALLINT, INTEGER, INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_price_by_model_year(SMALLINT, SMALLINT, INTEGER, INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_listing_favorites(INTEGER, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_listing_favorites(INTEGER, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_restricted_listings(DATE, DATE, VARCHAR) FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_restricted_listings(DATE, DATE, VARCHAR) TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_report_sold_listing_ratio() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_report_sold_listing_ratio() TO gaziden_app;

-- =============================================================================
-- 8. 12 TRIGGER FONKSİYONU — PUBLIC REVOKE + gaziden_app GRANT EXECUTE
-- =============================================================================
REVOKE EXECUTE ON FUNCTION public.fn_set_updated_at() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_set_updated_at() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_guard_listing_status_transition() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_guard_listing_status_transition() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_validate_vehicle_model_year() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_validate_vehicle_model_year() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_guard_vehicle_model_brand_change() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_guard_vehicle_model_brand_change() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_acquire_admin_guard_lock() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_acquire_admin_guard_lock() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_guard_last_active_admin() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_guard_last_active_admin() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_lock_parent_listing_on_image_change() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_lock_parent_listing_on_image_change() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_check_listing_images_integrity() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_check_listing_images_integrity() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_check_vehicle_has_listing() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_check_vehicle_has_listing() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_guard_moderation_history_dml() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_guard_moderation_history_dml() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_guard_moderation_history_sequence() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_guard_moderation_history_sequence() TO gaziden_app;

REVOKE EXECUTE ON FUNCTION public.fn_check_moderation_status_sync() FROM PUBLIC;
GRANT  EXECUTE ON FUNCTION public.fn_check_moderation_status_sync() TO gaziden_app;

COMMIT;
