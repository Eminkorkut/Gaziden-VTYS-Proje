-- =============================================================================
-- GAZİDEN — FAZ 5: 15 Gelişmiş Analitik Rapor Fonksiyonu (08_report_queries.sql)
-- =============================================================================
-- Amaç      : Mevcut C# InMemoryReportService içindeki 15 raporun tamamının
--             PostgreSQL RETURNS TABLE SQL/PLpgSQL fonksiyonları olarak
--             implementasyonu (Npgsql üzerinden parametrik çağrıya hazır).
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/08_report_queries.sql
--
-- Notlar    :
--   1. Bu fonksiyonlar salt okunur analitik rapor sözleşmesidir; Stored Procedure
--      gereksiniminden (05_procedures.sql) bağımsızdır.
--   2. p_scope değerleri: 'All', 'VisibleOnly', 'ActiveStatus', 'InactiveStatus',
--      'SoldStatus', 'RestrictedOnly'.
--   3. Tarih aralığı parametreleri (DATE) Türkiye yerel saati (Europe/Istanbul)
--      gün başlangıcı ve son gün dahil (end_date + 1 gün hariç) sınırıyla
--      UTC TIMESTAMPTZ alanlarıyla karşılaştırılır.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- Ortak kapsam doğrulama yardımcısı
CREATE OR REPLACE FUNCTION fn_report_matches_scope(
    p_scope             VARCHAR(20),
    p_listing_status    VARCHAR(20),
    p_moderation_status VARCHAR(20),
    p_owner_status      VARCHAR(20)
)
RETURNS BOOLEAN
LANGUAGE plpgsql
IMMUTABLE
AS $$
BEGIN
    CASE COALESCE(p_scope, 'All')
        WHEN 'All'            THEN RETURN TRUE;
        WHEN 'VisibleOnly'    THEN RETURN p_listing_status = 'Active'
                                      AND p_moderation_status = 'Unrestricted'
                                      AND p_owner_status = 'Active';
        WHEN 'ActiveStatus'   THEN RETURN p_listing_status = 'Active';
        WHEN 'InactiveStatus' THEN RETURN p_listing_status = 'Inactive';
        WHEN 'SoldStatus'     THEN RETURN p_listing_status = 'Sold';
        WHEN 'RestrictedOnly' THEN RETURN p_moderation_status = 'Restricted';
        ELSE
            RAISE EXCEPTION 'Geçersiz rapor kapsamı (p_scope): %', p_scope
                USING ERRCODE = '22023';
    END CASE;
END;
$$;

-- =============================================================================
-- R01: fn_report_listing_status_distribution — İlan Durum Dağılımı
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listing_status_distribution()
RETURNS TABLE (
    listing_status VARCHAR(20),
    status_label   VARCHAR(30),
    listing_count  BIGINT,
    ratio_pct      NUMERIC(5, 1)
)
LANGUAGE sql
STABLE
AS $$
    WITH totals AS (
        SELECT COUNT(*)::BIGINT AS total_count FROM listings
    ),
    statuses(listing_status, status_label, sort_ord) AS (
        VALUES
            ('Active'::VARCHAR(20),   'Aktif'::VARCHAR(30),   1),
            ('Inactive'::VARCHAR(20), 'Pasif'::VARCHAR(30),   2),
            ('Sold'::VARCHAR(20),     'Satıldı'::VARCHAR(30), 3)
    )
    SELECT
        s.listing_status,
        s.status_label,
        COUNT(l.listing_id)::BIGINT AS listing_count,
        CASE
            WHEN t.total_count = 0 THEN 0.0::NUMERIC(5, 1)
            ELSE ROUND((COUNT(l.listing_id)::NUMERIC * 100.0) / t.total_count, 1)::NUMERIC(5, 1)
        END AS ratio_pct
    FROM statuses s
    CROSS JOIN totals t
    LEFT JOIN listings l ON l.status = s.listing_status
    WHERE t.total_count > 0
    GROUP BY s.listing_status, s.status_label, s.sort_ord, t.total_count
    ORDER BY s.sort_ord;
$$;

-- =============================================================================
-- R02: fn_report_listings_by_city — Şehirlere Göre İlan Dağılımı
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listings_by_city(
    p_city_name VARCHAR(100) DEFAULT NULL,
    p_scope     VARCHAR(20)  DEFAULT 'All'
)
RETURNS TABLE (
    city_name     VARCHAR(100),
    total_count   BIGINT,
    visible_count BIGINT,
    avg_price     NUMERIC(12, 2),
    min_price     NUMERIC(12, 2),
    max_price     NUMERIC(12, 2)
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    RETURN QUERY
    SELECT
        c.name                                                                    AS city_name,
        COUNT(l.listing_id)::BIGINT                                               AS total_count,
        COUNT(l.listing_id) FILTER (
            WHERE l.status = 'Active'
              AND l.moderation_status = 'Unrestricted'
              AND u.status = 'Active'
        )::BIGINT                                                                 AS visible_count,
        ROUND(AVG(l.price), 2)::NUMERIC(12, 2)                                    AS avg_price,
        MIN(l.price)::NUMERIC(12, 2)                                              AS min_price,
        MAX(l.price)::NUMERIC(12, 2)                                              AS max_price
    FROM listings l
    JOIN users u     ON u.user_id     = l.owner_id
    JOIN districts d ON d.district_id = l.district_id
    JOIN cities c    ON c.city_id     = d.city_id
    WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
      AND (
          p_city_name IS NULL
          OR BTRIM(p_city_name) = ''
          OR LOWER(TRANSLATE(BTRIM(c.name), 'Iİ', 'ıi')) = LOWER(TRANSLATE(BTRIM(p_city_name), 'Iİ', 'ıi'))
      )
    GROUP BY c.name
    ORDER BY total_count DESC, c.name ASC;
END;
$$;

-- =============================================================================
-- R03: fn_report_listings_by_fuel_type — Yakıt Tipine Göre İlan Dağılımı
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listings_by_fuel_type(
    p_scope VARCHAR(20) DEFAULT 'All'
)
RETURNS TABLE (
    fuel_type     VARCHAR(30),
    listing_count BIGINT,
    avg_price     NUMERIC(12, 2),
    avg_mileage   INTEGER,
    ratio_pct     NUMERIC(5, 1)
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    RETURN QUERY
    WITH scoped AS (
        SELECT v.fuel_type, l.price, v.mileage
        FROM listings l
        JOIN users u    ON u.user_id    = l.owner_id
        JOIN vehicles v ON v.vehicle_id = l.vehicle_id
        WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
    ),
    tot AS (
        SELECT COUNT(*)::BIGINT AS total_cnt FROM scoped
    )
    SELECT
        s.fuel_type,
        COUNT(*)::BIGINT                                                          AS listing_count,
        ROUND(AVG(s.price), 2)::NUMERIC(12, 2)                                    AS avg_price,
        ROUND(AVG(s.mileage))::INTEGER                                            AS avg_mileage,
        CASE
            WHEN t.total_cnt = 0 THEN 0.0::NUMERIC(5, 1)
            ELSE ROUND((COUNT(*)::NUMERIC * 100.0) / t.total_cnt, 1)::NUMERIC(5, 1)
        END                                                                       AS ratio_pct
    FROM scoped s
    CROSS JOIN tot t
    GROUP BY s.fuel_type, t.total_cnt
    ORDER BY listing_count DESC, s.fuel_type ASC;
END;
$$;

-- =============================================================================
-- R04: fn_report_listings_by_date_range — Tarih Aralığına Göre İlanlar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listings_by_date_range(
    p_start_date DATE        DEFAULT NULL,
    p_end_date   DATE        DEFAULT NULL,
    p_brand_id   INTEGER     DEFAULT NULL,
    p_model_id   INTEGER     DEFAULT NULL,
    p_scope      VARCHAR(20) DEFAULT 'All'
)
RETURNS TABLE (
    listing_id       INTEGER,
    title            VARCHAR(150),
    brand_name       VARCHAR(100),
    model_name       VARCHAR(100),
    seller_full_name TEXT,
    price            NUMERIC(12, 2),
    listing_status   VARCHAR(20),
    created_at       TIMESTAMPTZ
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_start_ts TIMESTAMPTZ;
    v_end_excl TIMESTAMPTZ;
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    IF p_start_date IS NOT NULL AND p_end_date IS NOT NULL AND p_start_date > p_end_date THEN
        RAISE EXCEPTION 'Başlangıç tarihi bitiş tarihinden sonra olamaz.'
            USING ERRCODE = '22023';
    END IF;

    v_start_ts := CASE WHEN p_start_date IS NOT NULL THEN (p_start_date::TIMESTAMP AT TIME ZONE 'Europe/Istanbul') END;
    v_end_excl := CASE WHEN p_end_date   IS NOT NULL THEN ((p_end_date + 1)::TIMESTAMP AT TIME ZONE 'Europe/Istanbul') END;

    RETURN QUERY
    SELECT
        l.listing_id,
        l.title,
        b.name                                            AS brand_name,
        vm.name                                           AS model_name,
        BTRIM(u.first_name || ' ' || u.last_name)         AS seller_full_name,
        l.price,
        l.status                                          AS listing_status,
        l.created_at
    FROM listings l
    JOIN users u           ON u.user_id    = l.owner_id
    JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
    JOIN vehicle_models vm ON vm.model_id  = v.model_id
    JOIN brands b          ON b.brand_id   = vm.brand_id
    WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
      AND (v_start_ts IS NULL OR l.created_at >= v_start_ts)
      AND (v_end_excl IS NULL OR l.created_at <  v_end_excl)
      AND (p_brand_id IS NULL OR b.brand_id  = p_brand_id)
      AND (p_model_id IS NULL OR vm.model_id = p_model_id)
    ORDER BY l.created_at DESC, l.listing_id DESC;
END;
$$;

-- =============================================================================
-- R05: fn_report_user_listing_counts — Kullanıcı Başına İlan Sayısı (0 dahil)
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_user_listing_counts(
    p_min_listing_count INTEGER     DEFAULT 0,
    p_user_role         VARCHAR(20) DEFAULT NULL
)
RETURNS TABLE (
    user_id          INTEGER,
    full_name        TEXT,
    user_role        VARCHAR(20),
    user_status      VARCHAR(20),
    total_listings   BIGINT,
    active_listings  BIGINT,
    inactive_listings BIGINT,
    sold_listings    BIGINT,
    visible_listings BIGINT
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    IF COALESCE(p_min_listing_count, 0) < 0 THEN
        RAISE EXCEPTION 'Minimum ilan sayısı negatif olamaz.'
            USING ERRCODE = '22023';
    END IF;

    IF p_user_role IS NOT NULL AND p_user_role NOT IN ('User', 'Admin') THEN
        RAISE EXCEPTION 'Geçersiz kullanıcı rolü filtresi: %', p_user_role
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    SELECT
        s.user_id,
        s.full_name,
        s.role              AS user_role,
        s.status            AS user_status,
        s.total_listings,
        s.active_listings,
        s.inactive_listings,
        s.sold_listings,
        s.visible_listings
    FROM vw_user_listing_statistics s
    WHERE (p_user_role IS NULL OR s.role = p_user_role)
      AND s.total_listings >= COALESCE(p_min_listing_count, 0)
    ORDER BY s.total_listings DESC, s.full_name ASC, s.user_id ASC;
END;
$$;

-- =============================================================================
-- R06: fn_report_top_listing_users — En Fazla İlan Yayımlayan Kullanıcılar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_top_listing_users(
    p_result_limit INTEGER DEFAULT 10
)
RETURNS TABLE (
    rank_no          BIGINT,
    user_id          INTEGER,
    full_name        TEXT,
    total_listings   BIGINT,
    visible_listings BIGINT,
    sold_listings    BIGINT
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    IF p_result_limit IS NOT NULL AND p_result_limit <= 0 THEN
        RAISE EXCEPTION 'Sonuç limiti pozitif bir tamsayı olmalıdır.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    SELECT
        ROW_NUMBER() OVER (ORDER BY s.total_listings DESC, s.visible_listings DESC, s.full_name ASC, s.user_id ASC)::BIGINT AS rank_no,
        s.user_id,
        s.full_name,
        s.total_listings,
        s.visible_listings,
        s.sold_listings
    FROM vw_user_listing_statistics s
    WHERE s.total_listings >= 1
    ORDER BY s.total_listings DESC, s.visible_listings DESC, s.full_name ASC, s.user_id ASC
    LIMIT p_result_limit;
END;
$$;

-- =============================================================================
-- R07: fn_report_user_role_status — Kullanıcı Rol ve Hesap Durumu Dağılımı
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_user_role_status()
RETURNS TABLE (
    user_role   VARCHAR(20),
    user_status VARCHAR(20),
    user_count  BIGINT,
    ratio_pct   NUMERIC(5, 1)
)
LANGUAGE sql
STABLE
AS $$
    WITH tot AS (
        SELECT COUNT(*)::BIGINT AS total_cnt FROM users
    )
    SELECT
        u.role                                                                    AS user_role,
        u.status                                                                  AS user_status,
        COUNT(*)::BIGINT                                                          AS user_count,
        CASE
            WHEN t.total_cnt = 0 THEN 0.0::NUMERIC(5, 1)
            ELSE ROUND((COUNT(*)::NUMERIC * 100.0) / t.total_cnt, 1)::NUMERIC(5, 1)
        END                                                                       AS ratio_pct
    FROM users u
    CROSS JOIN tot t
    GROUP BY u.role, u.status, t.total_cnt
    ORDER BY
        CASE u.role WHEN 'User' THEN 0 ELSE 1 END,
        CASE u.status WHEN 'Active' THEN 0 ELSE 1 END;
$$;

-- =============================================================================
-- R08: fn_report_brand_listing_counts — Markalara Göre İlan Sayısı
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_brand_listing_counts(
    p_min_listing_count  INTEGER     DEFAULT NULL,
    p_include_empty      BOOLEAN     DEFAULT FALSE,
    p_scope              VARCHAR(20) DEFAULT 'All'
)
RETURNS TABLE (
    brand_id        INTEGER,
    brand_name      VARCHAR(100),
    total_listings  BIGINT,
    visible_listings BIGINT,
    sold_listings   BIGINT,
    avg_price       NUMERIC(12, 2)
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_min_count INTEGER;
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    v_min_count := COALESCE(p_min_listing_count, CASE WHEN COALESCE(p_include_empty, FALSE) THEN 0 ELSE 1 END);
    IF v_min_count < 0 THEN
        RAISE EXCEPTION 'Minimum ilan sayısı negatif olamaz.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    WITH scoped_listings AS (
        SELECT
            vm.brand_id,
            l.listing_id,
            l.price,
            l.status,
            (l.status = 'Active' AND l.moderation_status = 'Unrestricted' AND u.status = 'Active') AS is_visible
        FROM listings l
        JOIN users u           ON u.user_id    = l.owner_id
        JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
        JOIN vehicle_models vm ON vm.model_id  = v.model_id
        WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
    )
    SELECT
        b.brand_id,
        b.name                                                                    AS brand_name,
        COUNT(sl.listing_id)::BIGINT                                              AS total_listings,
        COUNT(sl.listing_id) FILTER (WHERE sl.is_visible)::BIGINT                 AS visible_listings,
        COUNT(sl.listing_id) FILTER (WHERE sl.status = 'Sold')::BIGINT            AS sold_listings,
        CASE
            WHEN COUNT(sl.listing_id) > 0 THEN ROUND(AVG(sl.price), 2)::NUMERIC(12, 2)
            ELSE NULL
        END                                                                       AS avg_price
    FROM brands b
    LEFT JOIN scoped_listings sl ON sl.brand_id = b.brand_id
    GROUP BY b.brand_id, b.name
    HAVING COUNT(sl.listing_id) >= v_min_count
    ORDER BY total_listings DESC, b.name ASC;
END;
$$;

-- =============================================================================
-- R09: fn_report_brand_model_average_price — Marka ve Modele Göre Ortalama Fiyat
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_brand_model_average_price(
    p_brand_id          INTEGER     DEFAULT NULL,
    p_model_id          INTEGER     DEFAULT NULL,
    p_min_model_year    SMALLINT    DEFAULT NULL,
    p_max_model_year    SMALLINT    DEFAULT NULL,
    p_min_listing_count INTEGER     DEFAULT 1,
    p_scope             VARCHAR(20) DEFAULT 'VisibleOnly'
)
RETURNS TABLE (
    brand_name    VARCHAR(100),
    model_name    VARCHAR(100),
    listing_count BIGINT,
    avg_price     NUMERIC(12, 2),
    min_price     NUMERIC(12, 2),
    max_price     NUMERIC(12, 2),
    avg_mileage   INTEGER
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    IF p_min_model_year IS NOT NULL AND p_max_model_year IS NOT NULL AND p_min_model_year > p_max_model_year THEN
        RAISE EXCEPTION 'Minimum model yılı maksimum model yılından büyük olamaz.'
            USING ERRCODE = '22023';
    END IF;

    IF COALESCE(p_min_listing_count, 1) < 0 THEN
        RAISE EXCEPTION 'Minimum ilan sayısı negatif olamaz.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    SELECT
        b.name                                 AS brand_name,
        vm.name                                AS model_name,
        COUNT(l.listing_id)::BIGINT            AS listing_count,
        ROUND(AVG(l.price), 2)::NUMERIC(12, 2) AS avg_price,
        MIN(l.price)::NUMERIC(12, 2)           AS min_price,
        MAX(l.price)::NUMERIC(12, 2)           AS max_price,
        ROUND(AVG(v.mileage))::INTEGER         AS avg_mileage
    FROM listings l
    JOIN users u           ON u.user_id    = l.owner_id
    JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
    JOIN vehicle_models vm ON vm.model_id  = v.model_id
    JOIN brands b          ON b.brand_id   = vm.brand_id
    WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
      AND (p_brand_id       IS NULL OR b.brand_id   = p_brand_id)
      AND (p_model_id       IS NULL OR vm.model_id  = p_model_id)
      AND (p_min_model_year IS NULL OR v.model_year >= p_min_model_year)
      AND (p_max_model_year IS NULL OR v.model_year <= p_max_model_year)
    GROUP BY b.brand_id, b.name, vm.model_id, vm.name
    HAVING COUNT(l.listing_id) >= COALESCE(p_min_listing_count, 1)
    ORDER BY avg_price DESC, b.name ASC, vm.name ASC;
END;
$$;

-- =============================================================================
-- R10: fn_report_listings_by_price_range — Fiyat Aralığına Göre Taşıtlar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listings_by_price_range(
    p_min_price NUMERIC(12, 2) DEFAULT NULL,
    p_max_price NUMERIC(12, 2) DEFAULT NULL,
    p_brand_id  INTEGER        DEFAULT NULL,
    p_model_id  INTEGER        DEFAULT NULL,
    p_city_name VARCHAR(100)   DEFAULT NULL,
    p_scope     VARCHAR(20)    DEFAULT 'VisibleOnly'
)
RETURNS TABLE (
    listing_id     INTEGER,
    title          VARCHAR(150),
    brand_name     VARCHAR(100),
    model_name     VARCHAR(100),
    model_year     SMALLINT,
    mileage        INTEGER,
    city_name      VARCHAR(100),
    price          NUMERIC(12, 2),
    listing_status VARCHAR(20)
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    IF (p_min_price IS NOT NULL AND p_min_price < 0) OR (p_max_price IS NOT NULL AND p_max_price < 0) THEN
        RAISE EXCEPTION 'Fiyat filtre değerleri negatif olamaz.'
            USING ERRCODE = '22023';
    END IF;

    IF p_min_price IS NOT NULL AND p_max_price IS NOT NULL AND p_min_price > p_max_price THEN
        RAISE EXCEPTION 'Minimum fiyat maksimum fiyattan büyük olamaz.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    SELECT
        l.listing_id,
        l.title,
        b.name       AS brand_name,
        vm.name      AS model_name,
        v.model_year,
        v.mileage,
        c.name       AS city_name,
        l.price,
        l.status     AS listing_status
    FROM listings l
    JOIN users u           ON u.user_id     = l.owner_id
    JOIN vehicles v        ON v.vehicle_id  = l.vehicle_id
    JOIN vehicle_models vm ON vm.model_id   = v.model_id
    JOIN brands b          ON b.brand_id    = vm.brand_id
    JOIN districts d       ON d.district_id = l.district_id
    JOIN cities c          ON c.city_id     = d.city_id
    WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
      AND (p_min_price IS NULL OR l.price >= p_min_price)
      AND (p_max_price IS NULL OR l.price <= p_max_price)
      AND (p_brand_id  IS NULL OR b.brand_id  = p_brand_id)
      AND (p_model_id  IS NULL OR vm.model_id = p_model_id)
      AND (
          p_city_name IS NULL
          OR BTRIM(p_city_name) = ''
          OR LOWER(TRANSLATE(BTRIM(c.name), 'Iİ', 'ıi')) = LOWER(TRANSLATE(BTRIM(p_city_name), 'Iİ', 'ıi'))
      )
    ORDER BY l.price ASC, l.created_at DESC, l.listing_id DESC;
END;
$$;

-- =============================================================================
-- R11: fn_report_above_average_price — Ortalama Fiyatın Üzerindeki İlanlar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_above_average_price(
    p_brand_id  INTEGER      DEFAULT NULL,
    p_model_id  INTEGER      DEFAULT NULL,
    p_city_name VARCHAR(100) DEFAULT NULL,
    p_scope     VARCHAR(20)  DEFAULT 'VisibleOnly'
)
RETURNS TABLE (
    listing_id      INTEGER,
    brand_name      VARCHAR(100),
    model_name      VARCHAR(100),
    title           VARCHAR(150),
    price           NUMERIC(12, 2),
    ref_avg_price   NUMERIC(12, 2),
    price_diff      NUMERIC(12, 2),
    above_avg_pct   NUMERIC(6, 1)
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    RETURN QUERY
    WITH scoped AS (
        SELECT
            l.listing_id,
            b.name  AS brand_name,
            vm.name AS model_name,
            l.title,
            l.price
        FROM listings l
        JOIN users u           ON u.user_id     = l.owner_id
        JOIN vehicles v        ON v.vehicle_id  = l.vehicle_id
        JOIN vehicle_models vm ON vm.model_id   = v.model_id
        JOIN brands b          ON b.brand_id    = vm.brand_id
        JOIN districts d       ON d.district_id = l.district_id
        JOIN cities c          ON c.city_id     = d.city_id
        WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
          AND (p_brand_id  IS NULL OR b.brand_id  = p_brand_id)
          AND (p_model_id  IS NULL OR vm.model_id = p_model_id)
          AND (
              p_city_name IS NULL
              OR BTRIM(p_city_name) = ''
              OR LOWER(TRANSLATE(BTRIM(c.name), 'Iİ', 'ıi')) = LOWER(TRANSLATE(BTRIM(p_city_name), 'Iİ', 'ıi'))
          )
    ),
    avg_ref AS (
        SELECT ROUND(AVG(s.price), 2)::NUMERIC(12, 2) AS avg_price FROM scoped s
    )
    SELECT
        s.listing_id,
        s.brand_name,
        s.model_name,
        s.title,
        s.price,
        a.avg_price                                                               AS ref_avg_price,
        (s.price - a.avg_price)::NUMERIC(12, 2)                                   AS price_diff,
        ROUND(((s.price - a.avg_price) / a.avg_price) * 100.0, 1)::NUMERIC(6, 1)  AS above_avg_pct
    FROM scoped s
    CROSS JOIN avg_ref a
    WHERE a.avg_price IS NOT NULL
      AND a.avg_price > 0
      AND s.price > a.avg_price
    ORDER BY s.price DESC, s.listing_id DESC;
END;
$$;

-- =============================================================================
-- R12: fn_report_price_by_model_year — Model Yılına Göre Fiyat Analizi
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_price_by_model_year(
    p_min_model_year SMALLINT    DEFAULT NULL,
    p_max_model_year SMALLINT    DEFAULT NULL,
    p_brand_id       INTEGER     DEFAULT NULL,
    p_model_id       INTEGER     DEFAULT NULL,
    p_scope          VARCHAR(20) DEFAULT 'VisibleOnly'
)
RETURNS TABLE (
    model_year    SMALLINT,
    listing_count BIGINT,
    avg_price     NUMERIC(12, 2),
    min_price     NUMERIC(12, 2),
    max_price     NUMERIC(12, 2),
    avg_mileage   INTEGER
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    IF p_min_model_year IS NOT NULL AND p_max_model_year IS NOT NULL AND p_min_model_year > p_max_model_year THEN
        RAISE EXCEPTION 'Minimum model yılı maksimum model yılından büyük olamaz.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    SELECT
        v.model_year,
        COUNT(l.listing_id)::BIGINT            AS listing_count,
        ROUND(AVG(l.price), 2)::NUMERIC(12, 2) AS avg_price,
        MIN(l.price)::NUMERIC(12, 2)           AS min_price,
        MAX(l.price)::NUMERIC(12, 2)           AS max_price,
        ROUND(AVG(v.mileage))::INTEGER         AS avg_mileage
    FROM listings l
    JOIN users u           ON u.user_id    = l.owner_id
    JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
    JOIN vehicle_models vm ON vm.model_id  = v.model_id
    JOIN brands b          ON b.brand_id   = vm.brand_id
    WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
      AND (p_min_model_year IS NULL OR v.model_year >= p_min_model_year)
      AND (p_max_model_year IS NULL OR v.model_year <= p_max_model_year)
      AND (p_brand_id       IS NULL OR b.brand_id   = p_brand_id)
      AND (p_model_id       IS NULL OR vm.model_id  = p_model_id)
    GROUP BY v.model_year
    ORDER BY v.model_year ASC;
END;
$$;

-- =============================================================================
-- R13: fn_report_listing_favorites — En Çok Favoriye Alınan İlanlar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_listing_favorites(
    p_result_limit INTEGER     DEFAULT 10,
    p_scope        VARCHAR(20) DEFAULT 'All'
)
RETURNS TABLE (
    rank_no        BIGINT,
    listing_id     INTEGER,
    title          VARCHAR(150),
    brand_name     VARCHAR(100),
    model_name     VARCHAR(100),
    price          NUMERIC(12, 2),
    favorite_count BIGINT,
    listing_status VARCHAR(20)
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    PERFORM fn_report_matches_scope(p_scope, 'Active', 'Unrestricted', 'Active');

    IF p_result_limit IS NOT NULL AND p_result_limit <= 0 THEN
        RAISE EXCEPTION 'Sonuç limiti pozitif bir tamsayı olmalıdır.'
            USING ERRCODE = '22023';
    END IF;

    RETURN QUERY
    WITH fav_ranked AS (
        SELECT
            l.listing_id,
            l.title,
            b.name                       AS brand_name,
            vm.name                      AS model_name,
            l.price,
            COUNT(f.user_id)::BIGINT     AS favorite_count,
            l.status                     AS listing_status,
            l.created_at
        FROM listings l
        JOIN users u           ON u.user_id    = l.owner_id
        JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
        JOIN vehicle_models vm ON vm.model_id  = v.model_id
        JOIN brands b          ON b.brand_id   = vm.brand_id
        JOIN favorites f       ON f.listing_id = l.listing_id
        WHERE fn_report_matches_scope(p_scope, l.status, l.moderation_status, u.status)
        GROUP BY l.listing_id, l.title, b.name, vm.name, l.price, l.status, l.created_at
        HAVING COUNT(f.user_id) > 0
    )
    SELECT
        ROW_NUMBER() OVER (ORDER BY fr.favorite_count DESC, fr.created_at DESC, fr.listing_id ASC)::BIGINT AS rank_no,
        fr.listing_id,
        fr.title,
        fr.brand_name,
        fr.model_name,
        fr.price,
        fr.favorite_count,
        fr.listing_status
    FROM fav_ranked fr
    ORDER BY fr.favorite_count DESC, fr.created_at DESC, fr.listing_id ASC
    LIMIT p_result_limit;
END;
$$;

-- =============================================================================
-- R14: fn_report_restricted_listings — Yönetici Tarafından Kısıtlanan İlanlar
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_restricted_listings(
    p_start_date        DATE         DEFAULT NULL,
    p_end_date          DATE         DEFAULT NULL,
    p_moderation_reason VARCHAR(100) DEFAULT NULL
)
RETURNS TABLE (
    listing_id        INTEGER,
    title             VARCHAR(150),
    owner_full_name   TEXT,
    listing_status    VARCHAR(20),
    moderation_reason VARCHAR(100),
    moderation_note   VARCHAR(500),
    moderated_at      TIMESTAMPTZ,
    admin_full_name   TEXT
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_start_ts TIMESTAMPTZ;
    v_end_excl TIMESTAMPTZ;
BEGIN
    IF p_start_date IS NOT NULL AND p_end_date IS NOT NULL AND p_start_date > p_end_date THEN
        RAISE EXCEPTION 'Başlangıç tarihi bitiş tarihinden sonra olamaz.'
            USING ERRCODE = '22023';
    END IF;

    v_start_ts := CASE WHEN p_start_date IS NOT NULL THEN (p_start_date::TIMESTAMP AT TIME ZONE 'Europe/Istanbul') END;
    v_end_excl := CASE WHEN p_end_date   IS NOT NULL THEN ((p_end_date + 1)::TIMESTAMP AT TIME ZONE 'Europe/Istanbul') END;

    RETURN QUERY
    SELECT
        r.listing_id,
        r.title,
        r.owner_full_name,
        r.listing_status,
        r.moderation_reason,
        r.moderation_note,
        r.moderated_at,
        r.admin_full_name
    FROM vw_restricted_listings r
    WHERE (v_start_ts IS NULL OR (r.moderated_at IS NOT NULL AND r.moderated_at >= v_start_ts))
      AND (v_end_excl IS NULL OR (r.moderated_at IS NOT NULL AND r.moderated_at <  v_end_excl))
      AND (
          p_moderation_reason IS NULL
          OR BTRIM(p_moderation_reason) = ''
          OR LOWER(TRANSLATE(BTRIM(COALESCE(r.moderation_reason, '')), 'Iİ', 'ıi'))
             = LOWER(TRANSLATE(BTRIM(p_moderation_reason), 'Iİ', 'ıi'))
      )
    ORDER BY r.moderated_at DESC NULLS LAST, r.listing_id DESC;
END;
$$;

-- =============================================================================
-- R15: fn_report_sold_listing_ratio — Marka Bazlı "Satıldı" İşaretli İlan Oranı
-- Not: Bu metrik gerçek finansal satış dönüşüm oranı değildir; yalnızca mevcut
--      ilanların kullanıcı tarafından 'Sold' olarak işaretlenme oranını hesaplar.
-- =============================================================================
CREATE OR REPLACE FUNCTION fn_report_sold_listing_ratio()
RETURNS TABLE (
    brand_name        VARCHAR(100),
    total_listings    BIGINT,
    sold_listings     BIGINT,
    sold_ratio_pct    NUMERIC(5, 1),
    active_listings   BIGINT,
    inactive_listings BIGINT
)
LANGUAGE sql
STABLE
AS $$
    SELECT
        b.name                                                                    AS brand_name,
        COUNT(l.listing_id)::BIGINT                                               AS total_listings,
        COUNT(l.listing_id) FILTER (WHERE l.status = 'Sold')::BIGINT              AS sold_listings,
        CASE
            WHEN COUNT(l.listing_id) = 0 THEN 0.0::NUMERIC(5, 1)
            ELSE ROUND((COUNT(l.listing_id) FILTER (WHERE l.status = 'Sold')::NUMERIC * 100.0) / COUNT(l.listing_id), 1)::NUMERIC(5, 1)
        END                                                                       AS sold_ratio_pct,
        COUNT(l.listing_id) FILTER (WHERE l.status = 'Active')::BIGINT            AS active_listings,
        COUNT(l.listing_id) FILTER (WHERE l.status = 'Inactive')::BIGINT          AS inactive_listings
    FROM listings l
    JOIN vehicles v        ON v.vehicle_id = l.vehicle_id
    JOIN vehicle_models vm ON vm.model_id  = v.model_id
    JOIN brands b          ON b.brand_id   = vm.brand_id
    GROUP BY b.brand_id, b.name
    ORDER BY sold_ratio_pct DESC, sold_listings DESC, b.name ASC;
$$;

COMMIT;
