# Gaziden — Varlık-İlişki (ER) Diyagramı

## 1. Mermaid ER Diyagramı (11 Varlık, 12 İlişki)

```mermaid
erDiagram
    USERS {
        int user_id PK
        varchar first_name
        varchar last_name
        varchar email UK
        varchar phone
        text password_hash
        varchar role
        varchar status
        timestamptz created_at
        timestamptz updated_at
    }

    BRANDS {
        int brand_id PK
        varchar name UK
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }

    VEHICLE_MODELS {
        int model_id PK
        int brand_id FK
        varchar name
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }

    VEHICLE_CATEGORIES {
        int category_id PK
        varchar name UK
        boolean is_active
    }

    VEHICLES {
        int vehicle_id PK
        int model_id FK
        int category_id FK
        varchar trim_level
        smallint model_year
        int mileage
        varchar fuel_type
        varchar transmission
        varchar body_type
        varchar color
        varchar vehicle_condition
        int engine_displacement_cc
        int engine_power_hp
        varchar drive_type
        boolean has_heavy_damage_record
        timestamptz created_at
        timestamptz updated_at
    }

    CITIES {
        int city_id PK
        varchar name UK
        char plate_code UK
    }

    DISTRICTS {
        int district_id PK
        int city_id FK
        varchar name
    }

    LISTINGS {
        int listing_id PK
        int owner_id FK
        int vehicle_id FK,UK
        int district_id FK
        varchar title
        text description
        numeric price
        varchar status
        varchar moderation_status
        boolean is_exchange_available
        boolean has_warranty
        timestamptz created_at
        timestamptz updated_at
        timestamptz sold_at
    }

    FAVORITES {
        int user_id PK,FK
        int listing_id PK,FK
        timestamptz created_at
    }

    LISTING_IMAGES {
        int image_id PK
        int listing_id FK
        bytea image_data
        varchar file_name
        varchar mime_type
        smallint display_order
        timestamptz created_at
    }

    MODERATION_HISTORY {
        int moderation_id PK
        int listing_id FK
        int admin_id FK
        varchar action_type
        varchar reason
        varchar note
        timestamptz created_at
    }

    USERS ||--o{ LISTINGS : "owns (1:N)"
    VEHICLES ||--o| LISTINGS : "listed_as (1:1)"
    BRANDS ||--o{ VEHICLE_MODELS : "has (1:N)"
    VEHICLE_MODELS ||--o{ VEHICLES : "classifies (1:N)"
    VEHICLE_CATEGORIES ||--o{ VEHICLES : "categorizes (1:N)"
    CITIES ||--o{ DISTRICTS : "contains (1:N)"
    DISTRICTS ||--o{ LISTINGS : "locates (1:N)"
    USERS ||--o{ FAVORITES : "bookmarks (1:N)"
    LISTINGS ||--o{ FAVORITES : "bookmarked_by (1:N)"
    LISTINGS ||--o{ LISTING_IMAGES : "has_photos (1:N)"
    LISTINGS ||--o{ MODERATION_HISTORY : "has_history (1:N)"
    USERS ||--o{ MODERATION_HISTORY : "moderates (1:N)"
```

## 2. Kavramsal Hedef Kardinalite ve Fiziksel Uygulama Garantileri

| İlişki | Kavramsal Hedef Kardinalite | Fiziksel Şema Garantisi (`01_schema.sql` / `02_constraints.sql`) | Programlama Katmanı Garantisi (`05_procedures.sql` / `06_triggers.sql`) |
|---|---|---|---|
| `VEHICLES` → `LISTINGS` | `1 : 1` (her taşıt tam 1 ilana bağlı) | `1 : 0..1` (`FK + UNIQUE(vehicle_id)`) | `sp_create_listing` / `sp_delete_listing` ve `trg_vehicle_require_listing`, `trg_listing_delete_require_vehicle_cleanup` ile garanti altına alındı |
| `LISTINGS` → `LISTING_IMAGES` | `1 : 1..10` (her ilanda en az 1, en fazla 10 fotoğraf ve 1. sırada kapak) | `1 : 0..10` (`display_order BETWEEN 1 AND 10` + `UNIQUE(listing_id, display_order)`) | `trg_listings_require_images` ve `trg_listing_images_integrity` constraint trigger'ları ile garanti altına alındı |
| `USERS` → `MODERATION_HISTORY` | Yalnızca aktif `Admin` rolündeki kullanıcı moderasyon kaydı oluşturabilir | Geçerli `users.user_id` FK (`ON DELETE RESTRICT`) | `sp_restrict_listing` / `sp_remove_listing_restriction` (`fn_assert_active_admin`) ve `trg_moderation_history_sequence_guard` ile garanti altına alındı |

## 3. Bileşik Anahtarlar ve Benzersizlik Notları
- `FAVORITES`: Bileşik birincil anahtar `(user_id, listing_id)`.
- `VEHICLE_MODELS`: Bileşik benzersiz ifade indeksi `(brand_id, normalized(name))`.
- `DISTRICTS`: Bileşik benzersiz ifade indeksi `(city_id, normalized(name))`.
- `LISTING_IMAGES`: Bileşik benzersiz kısıt `(listing_id, display_order)`.
- `MODERATION_HISTORY`: 3NF çalışması gereği `previous_status` ve `new_status` sütunlarını içermez.
