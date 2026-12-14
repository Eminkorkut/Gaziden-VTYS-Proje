-- =============================================================================
-- GAZİDEN — FAZ 5: Merkezi Görünürlük, Detay ve İstatistik View Yapıları (04_views.sql)
-- =============================================================================
-- Amaç      : 6 temel View (vw_visible_listings, vw_listing_details,
--             vw_user_listing_statistics, vw_brand_statistics,
--             vw_listing_favorite_counts, vw_restricted_listings) tanımlanması.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/04_views.sql
-- Güvenlik  : Hiçbir View kullanıcı parola özetini (password_hash) veya
--             toplu BYTEA fotoğraf verilerini (image_data) döndürmez.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- VIEW 01: vw_visible_listings — Merkezi İlan Görünürlüğü
-- Kural: listings.status = 'Active'
--    AND listings.moderation_status = 'Unrestricted'
--    AND users.status = 'Active'
-- Not: Marka, model veya kategori pasifleştirilmesi mevcut görünürlüğü kapatmaz.
--      Her ilan en fazla 1 satır üretir; kapak fotoğrafının yalnızca metadata
--      bilgisi (cover_image_id, cover_file_name, cover_mime_type) döndürülür.
-- =============================================================================
CREATE OR REPLACE VIEW vw_visible_listings AS
SELECT
    l.listing_id,
    l.owner_id,
    l.vehicle_id,
    b.brand_id,
    b.name                      AS brand_name,
    vm.model_id,
    vm.name                     AS model_name,
    vc.category_id,
    vc.name                     AS category_name,
    l.title,
    v.model_year,
    v.mileage,
    l.price,
    v.fuel_type,
    v.transmission,
    v.body_type,
    v.color,
    v.vehicle_condition,
    c.city_id,
    c.name                      AS city_name,
    d.district_id,
    d.name                      AS district_name,
    l.status,
    l.moderation_status,
    l.created_at,
    l.updated_at,
    ci.image_id                 AS cover_image_id,
    ci.file_name                AS cover_file_name,
    ci.mime_type                AS cover_mime_type
FROM listings l
JOIN users u               ON u.user_id      = l.owner_id
JOIN vehicles v            ON v.vehicle_id   = l.vehicle_id
JOIN vehicle_models vm     ON vm.model_id    = v.model_id
JOIN brands b              ON b.brand_id     = vm.brand_id
JOIN vehicle_categories vc ON vc.category_id = v.category_id
JOIN districts d           ON d.district_id  = l.district_id
JOIN cities c              ON c.city_id      = d.city_id
LEFT JOIN listing_images ci
    ON ci.listing_id = l.listing_id
   AND ci.display_order = 1
WHERE l.status = 'Active'
  AND l.moderation_status = 'Unrestricted'
  AND u.status = 'Active';

COMMENT ON VIEW vw_visible_listings IS
    'Genel kullanıcılara görünür (Active + Unrestricted + aktif satıcı) ilanların özet listesi; BYTEA ve password_hash içermez.';

-- =============================================================================
-- VIEW 02: vw_listing_details — İlan Detay Görünümü
-- Not: Tüm durumlardaki ilanları içerir; yetkisiz genel erişim kısıtlaması
--      uygulama/sorgu katmanında görünürlük veya sahiplik kontrolüyle uygulanır.
--      Galeri fotoğrafları ayrı sorgu ile listing_images tablosundan alınır.
-- =============================================================================
CREATE OR REPLACE VIEW vw_listing_details AS
SELECT
    l.listing_id,
    l.owner_id,
    l.vehicle_id,
    b.brand_id,
    b.name                                                      AS brand_name,
    vm.model_id,
    vm.name                                                     AS model_name,
    vc.category_id,
    vc.name                                                     AS category_name,
    l.title,
    l.description,
    l.price,
    l.status,
    l.moderation_status,
    (l.status = 'Active'
     AND l.moderation_status = 'Unrestricted'
     AND u.status = 'Active')                                   AS is_publicly_visible,
    l.is_exchange_available,
    l.has_warranty,
    l.created_at,
    l.updated_at,
    l.sold_at,
    v.trim_level,
    v.model_year,
    v.mileage,
    v.fuel_type,
    v.transmission,
    v.body_type,
    v.color,
    v.vehicle_condition,
    v.engine_displacement_cc,
    v.engine_power_hp,
    v.drive_type,
    v.has_heavy_damage_record,
    c.city_id,
    c.name                                                      AS city_name,
    c.plate_code                                                AS city_plate_code,
    d.district_id,
    d.name                                                      AS district_name,
    u.first_name                                                AS seller_first_name,
    u.last_name                                                 AS seller_last_name,
    BTRIM(u.first_name || ' ' || u.last_name)                   AS seller_full_name,
    u.phone                                                     AS seller_phone,
    u.status                                                    AS seller_status,
    u.created_at                                                AS seller_membership_date,
    COALESCE(img_stats.image_count, 0)::INTEGER                 AS image_count,
    img_stats.cover_image_id
FROM listings l
JOIN users u               ON u.user_id      = l.owner_id
JOIN vehicles v            ON v.vehicle_id   = l.vehicle_id
JOIN vehicle_models vm     ON vm.model_id    = v.model_id
JOIN brands b              ON b.brand_id     = vm.brand_id
JOIN vehicle_categories vc ON vc.category_id = v.category_id
JOIN districts d           ON d.district_id  = l.district_id
JOIN cities c              ON c.city_id      = d.city_id
LEFT JOIN LATERAL (
    SELECT
        COUNT(*)                                          AS image_count,
        MIN(li.image_id) FILTER (WHERE li.display_order = 1) AS cover_image_id
    FROM listing_images li
    WHERE li.listing_id = l.listing_id
) img_stats ON TRUE;

COMMENT ON VIEW vw_listing_details IS
    'ListingDetailModel gereksinimlerini karşılayan tam ilişkisel ilan detay görünümü; galeri BYTEA verilerini içermez.';

-- =============================================================================
-- VIEW 03: vw_user_listing_statistics — Kullanıcı İlan ve Favori İstatistikleri
-- Not: Hiç ilanı olmayan kullanıcılar LEFT JOIN ile sonuçta korunur.
--      Ham durum sayımları ile görünür ilan sayısı ayrı sütunlarda sunulur.
-- =============================================================================
CREATE OR REPLACE VIEW vw_user_listing_statistics AS
WITH listing_agg AS (
    SELECT
        l.owner_id,
        COUNT(*)                                                                  AS total_listings,
        COUNT(*) FILTER (WHERE l.status = 'Active')                               AS active_listings,
        COUNT(*) FILTER (WHERE l.status = 'Inactive')                             AS inactive_listings,
        COUNT(*) FILTER (WHERE l.status = 'Sold')                                 AS sold_listings,
        COUNT(*) FILTER (WHERE l.moderation_status = 'Restricted')                AS restricted_listings,
        COUNT(*) FILTER (WHERE l.status = 'Active'
                           AND l.moderation_status = 'Unrestricted')              AS active_unrestricted_listings
    FROM listings l
    GROUP BY l.owner_id
),
favorite_agg AS (
    SELECT
        f.user_id,
        COUNT(*) AS favorite_count
    FROM favorites f
    GROUP BY f.user_id
)
SELECT
    u.user_id,
    u.first_name,
    u.last_name,
    BTRIM(u.first_name || ' ' || u.last_name)                                     AS full_name,
    u.email,
    u.role,
    u.status,
    u.created_at,
    COALESCE(la.total_listings, 0)::BIGINT                                        AS total_listings,
    COALESCE(la.active_listings, 0)::BIGINT                                       AS active_listings,
    COALESCE(la.inactive_listings, 0)::BIGINT                                     AS inactive_listings,
    COALESCE(la.sold_listings, 0)::BIGINT                                         AS sold_listings,
    COALESCE(la.restricted_listings, 0)::BIGINT                                   AS restricted_listings,
    CASE
        WHEN u.status = 'Active' THEN COALESCE(la.active_unrestricted_listings, 0)::BIGINT
        ELSE 0::BIGINT
    END                                                                           AS visible_listings,
    COALESCE(fa.favorite_count, 0)::BIGINT                                        AS favorite_count
FROM users u
LEFT JOIN listing_agg la  ON la.owner_id = u.user_id
LEFT JOIN favorite_agg fa ON fa.user_id  = u.user_id;

COMMENT ON VIEW vw_user_listing_statistics IS
    'ProfileControl ve UserManagementControl için kullanıcı bazlı ilan ve favori istatistikleri (0 ilan sahipleri dahil).';

-- =============================================================================
-- VIEW 04: vw_brand_statistics — Marka ve Model Katalog İstatistikleri
-- Not: Çoklu JOIN fan-out hatasını önlemek için model ve ilan sayımları ayrı
--      CTE'lerde hesaplanıp brands tablosuna birleştirilir.
-- =============================================================================
CREATE OR REPLACE VIEW vw_brand_statistics AS
WITH model_agg AS (
    SELECT
        vm.brand_id,
        COUNT(*)                                    AS model_count,
        COUNT(*) FILTER (WHERE vm.is_active)        AS active_model_count
    FROM vehicle_models vm
    GROUP BY vm.brand_id
),
listing_agg AS (
    SELECT
        vm.brand_id,
        COUNT(l.listing_id)                                                       AS listing_count,
        COUNT(l.listing_id) FILTER (
            WHERE l.status = 'Active'
              AND l.moderation_status = 'Unrestricted'
              AND u.status = 'Active'
        )                                                                         AS visible_listing_count,
        COUNT(l.listing_id) FILTER (WHERE l.status = 'Sold')                      AS sold_listing_count
    FROM vehicle_models vm
    JOIN vehicles v  ON v.model_id   = vm.model_id
    JOIN listings l  ON l.vehicle_id = v.vehicle_id
    JOIN users u     ON u.user_id    = l.owner_id
    GROUP BY vm.brand_id
)
SELECT
    b.brand_id,
    b.name                                                                        AS brand_name,
    b.is_active,
    b.created_at,
    b.updated_at,
    COALESCE(ma.model_count, 0)::BIGINT                                           AS model_count,
    COALESCE(ma.active_model_count, 0)::BIGINT                                    AS active_model_count,
    CASE
        WHEN b.is_active THEN COALESCE(ma.active_model_count, 0)::BIGINT
        ELSE 0::BIGINT
    END                                                                           AS usable_model_count,
    COALESCE(la.listing_count, 0)::BIGINT                                         AS listing_count,
    COALESCE(la.visible_listing_count, 0)::BIGINT                                 AS visible_listing_count,
    COALESCE(la.sold_listing_count, 0)::BIGINT                                    AS sold_listing_count
FROM brands b
LEFT JOIN model_agg ma   ON ma.brand_id = b.brand_id
LEFT JOIN listing_agg la ON la.brand_id = b.brand_id;

COMMENT ON VIEW vw_brand_statistics IS
    'VehicleManagementControl için fan-out riski olmadan hesaplanan marka, model ve ilan istatistikleri.';

-- =============================================================================
-- VIEW 05: vw_listing_favorite_counts — İlan Favori Sayıları
-- Not: Favorisi olmayan ilanlar 0 ile sonuçta yer alır; yayın/moderasyon
--      durumundan bağımsız olarak mevcut tüm favori ilişkileri korunur.
-- =============================================================================
CREATE OR REPLACE VIEW vw_listing_favorite_counts AS
SELECT
    l.listing_id,
    l.title,
    l.status,
    l.moderation_status,
    (l.status = 'Active'
     AND l.moderation_status = 'Unrestricted'
     AND u.status = 'Active')                                   AS is_publicly_visible,
    COUNT(f.user_id)::BIGINT                                    AS favorite_count
FROM listings l
JOIN users u      ON u.user_id    = l.owner_id
LEFT JOIN favorites f ON f.listing_id = l.listing_id
GROUP BY l.listing_id, l.title, l.status, l.moderation_status, u.status;

COMMENT ON VIEW vw_listing_favorite_counts IS
    'Her ilan için toplam favori sayısını (0 dahil) ve genel görünürlük bayrağını döndürür.';

-- =============================================================================
-- VIEW 06: vw_restricted_listings — Güncel Kısıtlanmış İlanlar
-- Not: LATERAL + ORDER BY created_at DESC, moderation_id DESC ile her ilan
--      için yalnızca en güncel Restrict kaydı deterministik seçilir (tekrar yok).
-- =============================================================================
CREATE OR REPLACE VIEW vw_restricted_listings AS
SELECT
    l.listing_id,
    l.title,
    l.owner_id,
    BTRIM(owner_u.first_name || ' ' || owner_u.last_name)       AS owner_full_name,
    l.status                                                    AS listing_status,
    l.moderation_status,
    mh.moderation_id,
    mh.reason                                                   AS moderation_reason,
    mh.note                                                     AS moderation_note,
    mh.created_at                                               AS moderated_at,
    mh.admin_id,
    BTRIM(admin_u.first_name || ' ' || admin_u.last_name)       AS admin_full_name
FROM listings l
JOIN users owner_u ON owner_u.user_id = l.owner_id
LEFT JOIN LATERAL (
    SELECT
        h.moderation_id,
        h.admin_id,
        h.reason,
        h.note,
        h.created_at
    FROM moderation_history h
    WHERE h.listing_id = l.listing_id
      AND h.action_type = 'Restrict'
    ORDER BY h.created_at DESC, h.moderation_id DESC
    LIMIT 1
) mh ON TRUE
LEFT JOIN users admin_u ON admin_u.user_id = mh.admin_id
WHERE l.moderation_status = 'Restricted';

COMMENT ON VIEW vw_restricted_listings IS
    'Yönetici tarafından kısıtlanmış ilanları en güncel Restrict geçmiş kaydı ve yönetici bilgisiyle tekil olarak listeler.';

COMMIT;
