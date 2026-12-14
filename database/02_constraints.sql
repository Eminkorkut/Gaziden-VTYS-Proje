-- =============================================================================
-- GAZİDEN — FAZ 4: İlişkisel Bütünlük ve Alan Kısıtları (02_constraints.sql)
-- =============================================================================
-- Amaç      : 12 Foreign Key (8 RESTRICT, 4 CASCADE), tablo düzeyindeki
--             UNIQUE kısıtları ve tüm CHECK kısıtlarının tanımlanması.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/02_constraints.sql
-- Not       : Metin tabanlı büyük-küçük harf/Türkçe normalizasyonlu benzersizlik
--             kuralları (6 adet expression unique index) 03_indexes.sql dosyasındadır.
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

-- =============================================================================
-- BÖLÜM 1: FOREIGN KEY KISITLARI (Toplam 12: 8 RESTRICT, 4 CASCADE)
-- =============================================================================

-- 1. vehicle_models.brand_id -> brands.brand_id (RESTRICT)
ALTER TABLE vehicle_models
    ADD CONSTRAINT fk_vehicle_models_brand
    FOREIGN KEY (brand_id) REFERENCES brands (brand_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 2. vehicles.model_id -> vehicle_models.model_id (RESTRICT)
ALTER TABLE vehicles
    ADD CONSTRAINT fk_vehicles_model
    FOREIGN KEY (model_id) REFERENCES vehicle_models (model_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 3. vehicles.category_id -> vehicle_categories.category_id (RESTRICT)
ALTER TABLE vehicles
    ADD CONSTRAINT fk_vehicles_category
    FOREIGN KEY (category_id) REFERENCES vehicle_categories (category_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 4. districts.city_id -> cities.city_id (RESTRICT)
ALTER TABLE districts
    ADD CONSTRAINT fk_districts_city
    FOREIGN KEY (city_id) REFERENCES cities (city_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 5. listings.owner_id -> users.user_id (RESTRICT)
ALTER TABLE listings
    ADD CONSTRAINT fk_listings_owner
    FOREIGN KEY (owner_id) REFERENCES users (user_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 6. listings.vehicle_id -> vehicles.vehicle_id (RESTRICT)
ALTER TABLE listings
    ADD CONSTRAINT fk_listings_vehicle
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 7. listings.district_id -> districts.district_id (RESTRICT)
ALTER TABLE listings
    ADD CONSTRAINT fk_listings_district
    FOREIGN KEY (district_id) REFERENCES districts (district_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- 8. favorites.user_id -> users.user_id (CASCADE)
ALTER TABLE favorites
    ADD CONSTRAINT fk_favorites_user
    FOREIGN KEY (user_id) REFERENCES users (user_id)
    ON DELETE CASCADE
    ON UPDATE NO ACTION;

-- 9. favorites.listing_id -> listings.listing_id (CASCADE)
ALTER TABLE favorites
    ADD CONSTRAINT fk_favorites_listing
    FOREIGN KEY (listing_id) REFERENCES listings (listing_id)
    ON DELETE CASCADE
    ON UPDATE NO ACTION;

-- 10. listing_images.listing_id -> listings.listing_id (CASCADE)
ALTER TABLE listing_images
    ADD CONSTRAINT fk_listing_images_listing
    FOREIGN KEY (listing_id) REFERENCES listings (listing_id)
    ON DELETE CASCADE
    ON UPDATE NO ACTION;

-- 11. moderation_history.listing_id -> listings.listing_id (CASCADE)
ALTER TABLE moderation_history
    ADD CONSTRAINT fk_moderation_history_listing
    FOREIGN KEY (listing_id) REFERENCES listings (listing_id)
    ON DELETE CASCADE
    ON UPDATE NO ACTION;

-- 12. moderation_history.admin_id -> users.user_id (RESTRICT)
ALTER TABLE moderation_history
    ADD CONSTRAINT fk_moderation_history_admin
    FOREIGN KEY (admin_id) REFERENCES users (user_id)
    ON DELETE RESTRICT
    ON UPDATE NO ACTION;

-- =============================================================================
-- BÖLÜM 2: TABLO DÜZEYİ UNIQUE KISITLARI (3 adet; kalan 6 metin kuralı 03_indexes.sql'de)
-- =============================================================================

ALTER TABLE cities
    ADD CONSTRAINT uq_cities_plate_code UNIQUE (plate_code);

ALTER TABLE listings
    ADD CONSTRAINT uq_listings_vehicle_id UNIQUE (vehicle_id);

ALTER TABLE listing_images
    ADD CONSTRAINT uq_listing_images_listing_order UNIQUE (listing_id, display_order);

-- =============================================================================
-- BÖLÜM 3: CHECK KISITLARI
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 3.1. users CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE users
    ADD CONSTRAINT chk_users_first_name_not_blank
        CHECK (LENGTH(BTRIM(first_name)) > 0),
    ADD CONSTRAINT chk_users_last_name_not_blank
        CHECK (LENGTH(BTRIM(last_name)) > 0),
    ADD CONSTRAINT chk_users_email_basic
        CHECK (LENGTH(BTRIM(email)) >= 5 AND POSITION('@' IN BTRIM(email)) > 1 AND POSITION('..' IN email) = 0),
    ADD CONSTRAINT chk_users_phone_format
        CHECK (REGEXP_REPLACE(BTRIM(phone), '[\s\-\(\)]', '', 'g') ~ '^(\+90|0)?5[0-9]{9}$'),
    ADD CONSTRAINT chk_users_password_hash_not_blank
        CHECK (LENGTH(BTRIM(password_hash)) > 0),
    ADD CONSTRAINT chk_users_role
        CHECK (role IN ('User', 'Admin')),
    ADD CONSTRAINT chk_users_status
        CHECK (status IN ('Active', 'Inactive')),
    ADD CONSTRAINT chk_users_updated_at
        CHECK (updated_at IS NULL OR updated_at >= created_at);

-- -----------------------------------------------------------------------------
-- 3.2. brands CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE brands
    ADD CONSTRAINT chk_brands_name_not_blank
        CHECK (LENGTH(BTRIM(name)) > 0),
    ADD CONSTRAINT chk_brands_updated_at
        CHECK (updated_at IS NULL OR updated_at >= created_at);

-- -----------------------------------------------------------------------------
-- 3.3. vehicle_models CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE vehicle_models
    ADD CONSTRAINT chk_vehicle_models_name_not_blank
        CHECK (LENGTH(BTRIM(name)) > 0),
    ADD CONSTRAINT chk_vehicle_models_updated_at
        CHECK (updated_at IS NULL OR updated_at >= created_at);

-- -----------------------------------------------------------------------------
-- 3.4. vehicle_categories CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE vehicle_categories
    ADD CONSTRAINT chk_vehicle_categories_name_not_blank
        CHECK (LENGTH(BTRIM(name)) > 0);

-- -----------------------------------------------------------------------------
-- 3.5. cities ve districts CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE cities
    ADD CONSTRAINT chk_cities_name_not_blank
        CHECK (LENGTH(BTRIM(name)) > 0),
    ADD CONSTRAINT chk_cities_plate_code_format
        CHECK (plate_code ~ '^[0-9]{2}$' AND CAST(plate_code AS SMALLINT) BETWEEN 1 AND 81);

ALTER TABLE districts
    ADD CONSTRAINT chk_districts_name_not_blank
        CHECK (LENGTH(BTRIM(name)) > 0);

-- -----------------------------------------------------------------------------
-- 3.6. vehicles CHECK kısıtları (MockVehicleCatalog.cs gerçek değerleriyle uyumlu)
-- Not: Güncel yıla dinamik üst sınır kontrolü (model_year <= EXTRACT(YEAR FROM CURRENT_DATE))
--      CHECK kısıtında zaman bağımlılığı nedeniyle dump/restore sorunları oluşturabileceği için
--      statik alt sınır (1950) burada, dinamik güncel yıl denetimi ise Faz 5 trigger/procedure
--      katmanında uygulanacaktır.
-- -----------------------------------------------------------------------------
ALTER TABLE vehicles
    ADD CONSTRAINT chk_vehicles_trim_level_not_blank
        CHECK (trim_level IS NULL OR LENGTH(BTRIM(trim_level)) > 0),
    ADD CONSTRAINT chk_vehicles_model_year
        CHECK (model_year >= 1950 AND model_year <= 2100),
    ADD CONSTRAINT chk_vehicles_mileage
        CHECK (mileage BETWEEN 0 AND 2000000),
    ADD CONSTRAINT chk_vehicles_fuel_type
        CHECK (fuel_type IN ('Benzin', 'Dizel', 'LPG & Benzin', 'Hibrit', 'Elektrik')),
    ADD CONSTRAINT chk_vehicles_transmission
        CHECK (transmission IN ('Manuel', 'Otomatik', 'Yarı Otomatik')),
    ADD CONSTRAINT chk_vehicles_body_type
        CHECK (body_type IN ('Sedan', 'Hatchback', 'SUV', 'Coupe', 'Station Wagon', 'Cabrio', 'MPV')),
    ADD CONSTRAINT chk_vehicles_color
        CHECK (color IN ('Beyaz', 'Siyah', 'Gri', 'Gümüş', 'Mavi', 'Kırmızı', 'Yeşil', 'Kahverengi', 'Diğer')),
    ADD CONSTRAINT chk_vehicles_condition
        CHECK (vehicle_condition IN ('İkinci El', 'Sıfır')),
    ADD CONSTRAINT chk_vehicles_drive_type
        CHECK (drive_type IS NULL OR drive_type IN ('Önden Çekiş', 'Arkadan İtiş', 'Dört Tekerlekten Çekiş', 'Belirtilmemiş')),
    ADD CONSTRAINT chk_vehicles_engine_displacement
        CHECK (engine_displacement_cc IS NULL OR (engine_displacement_cc BETWEEN 600 AND 8000)),
    ADD CONSTRAINT chk_vehicles_electric_displacement
        CHECK (fuel_type <> 'Elektrik' OR engine_displacement_cc IS NULL),
    ADD CONSTRAINT chk_vehicles_engine_power
        CHECK (engine_power_hp IS NULL OR (engine_power_hp BETWEEN 40 AND 1500)),
    ADD CONSTRAINT chk_vehicles_updated_at
        CHECK (updated_at IS NULL OR updated_at >= created_at);

-- -----------------------------------------------------------------------------
-- 3.7. listings CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE listings
    ADD CONSTRAINT chk_listings_title_length
        CHECK (LENGTH(BTRIM(title)) BETWEEN 10 AND 150),
    ADD CONSTRAINT chk_listings_description_length
        CHECK (LENGTH(BTRIM(description)) BETWEEN 20 AND 5000),
    ADD CONSTRAINT chk_listings_price
        CHECK (price > 0 AND price <= 100000000.00),
    ADD CONSTRAINT chk_listings_status
        CHECK (status IN ('Active', 'Inactive', 'Sold')),
    ADD CONSTRAINT chk_listings_moderation_status
        CHECK (moderation_status IN ('Unrestricted', 'Restricted')),
    ADD CONSTRAINT chk_listings_sold_at_consistency
        CHECK (
            (status = 'Sold' AND sold_at IS NOT NULL AND sold_at >= created_at)
            OR
            (status IN ('Active', 'Inactive') AND sold_at IS NULL)
        ),
    ADD CONSTRAINT chk_listings_updated_at
        CHECK (updated_at IS NULL OR updated_at >= created_at);

-- -----------------------------------------------------------------------------
-- 3.8. listing_images CHECK kısıtları
-- -----------------------------------------------------------------------------
ALTER TABLE listing_images
    ADD CONSTRAINT chk_listing_images_data_size
        CHECK (octet_length(image_data) > 0 AND octet_length(image_data) <= 10485760),
    ADD CONSTRAINT chk_listing_images_file_name_not_blank
        CHECK (LENGTH(BTRIM(file_name)) > 0),
    ADD CONSTRAINT chk_listing_images_mime_type
        CHECK (mime_type IN ('image/jpeg', 'image/png')),
    ADD CONSTRAINT chk_listing_images_display_order
        CHECK (display_order BETWEEN 1 AND 10);

-- -----------------------------------------------------------------------------
-- 3.9. moderation_history CHECK kısıtları (ListingModerationForm.cs değerleriyle uyumlu)
-- -----------------------------------------------------------------------------
ALTER TABLE moderation_history
    ADD CONSTRAINT chk_moderation_history_action_type
        CHECK (action_type IN ('Restrict', 'RemoveRestriction')),
    ADD CONSTRAINT chk_moderation_history_reason_values
        CHECK (
            reason IS NULL OR reason IN (
                'Yanıltıcı ilan bilgisi',
                'Uygunsuz içerik',
                'Mükerrer ilan',
                'Hatalı fiyat veya araç bilgisi',
                'Platform kurallarına aykırılık',
                'Diğer'
            )
        ),
    ADD CONSTRAINT chk_moderation_history_restrict_reason
        CHECK (
            (action_type = 'Restrict' AND reason IS NOT NULL)
            OR
            (action_type = 'RemoveRestriction' AND reason IS NULL)
        ),
    ADD CONSTRAINT chk_moderation_history_other_note
        CHECK (reason IS DISTINCT FROM 'Diğer' OR (note IS NOT NULL AND LENGTH(BTRIM(note)) > 0)),
    ADD CONSTRAINT chk_moderation_history_note_not_blank
        CHECK (note IS NULL OR LENGTH(BTRIM(note)) > 0);

COMMIT;
