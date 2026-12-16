# Gaziden — Normalizasyon Analizi (UNF → 1NF → 2NF → 3NF)

## 1. UNF (Normalize Edilmemiş İlişki)

Platformdaki bütün verilerin tek bir birleşik yapıda tutulduğu temsili başlangıç ilişkisi (tekrarlanan gruplar `{...}` ile gösterilmiştir):

`PLATFORM_UNF(listing_id, title, description, price, status, moderation_status, is_exchange_available, has_warranty, listing_created_at, listing_updated_at, sold_at, owner_id, owner_first_name, owner_last_name, owner_email, owner_phone, owner_password_hash, owner_role, owner_status, vehicle_id, brand_id, brand_name, model_id, model_name, category_id, category_name, trim_level, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition, engine_displacement_cc, engine_power_hp, drive_type, has_heavy_damage_record, city_id, city_name, plate_code, district_id, district_name, {image_id, image_data, file_name, mime_type, display_order, image_created_at}, {fav_user_id, fav_user_name, fav_created_at}, {moderation_id, admin_id, admin_name, action_type, previous_status, new_status, reason, note, moderation_created_at})`

**UNF Sorunları:** Tek satırda çoklu fotoğraf, çoklu favori ve çoklu moderasyon kayıtları (tekrarlanan gruplar); kullanıcı, marka, model ve şehir verilerinin her ilanda tekrarlanması.

---

## 2. 1NF (Birinci Normal Form)

**Kural:** Her hücre atomik (bölünemez) değer taşımalı ve tekrarlanan gruplar bağımsız ilişkilere ayrılmalıdır.

- Fotoğraf grubu → `listing_images(image_id, listing_id, image_data, file_name, mime_type, display_order, created_at)`
- Favori grubu → `favorites_1nf(user_id, listing_id, user_first_name, user_last_name, listing_title, created_at)`
- Moderasyon grubu → `moderation_history_1nf(moderation_id, listing_id, admin_id, admin_name, action_type, previous_status, new_status, reason, note, created_at)`
- Kalan ana ilan satırı artık atomik değerlidir ancak bileşik/geçişli bağımlılıklar barındırır.

---

## 3. 2NF (İkinci Normal Form)

**Kural:** İlişki 1NF olmalı ve hiçbir anahtar olmayan nitelik, aday anahtarın yalnızca bir parçasına (kısmi fonksiyonel bağımlılık) bağlı olmamalıdır.

Özellikle bileşik anahtarlı `favorites_1nf` ilişkisinde aday anahtar `(user_id, listing_id)` çiftidir:
- `user_id → user_first_name, user_last_name` *(kısmi bağımlılık — 2NF ihlali)*
- `listing_id → listing_title` *(kısmi bağımlılık — 2NF ihlali)*
- `(user_id, listing_id) → created_at` *(tam fonksiyonel bağımlılık)*

Kısmi bağımlı nitelikler kendi tablolarına (`users`, `listings`) ayrıldığında geriye yalnızca tam bağımlı `favorites(user_id, listing_id, created_at)` kalır ve 2NF sağlanır.

---

## 4. 3NF (Üçüncü Normal Form)

**Kural:** İlişki 2NF olmalı ve hiçbir anahtar olmayan nitelik, bir aday anahtara başka bir anahtar olmayan nitelik üzerinden geçişli olarak (transitive dependency) bağlı olmamalıdır.

1. **Marka → Model → Taşıt Ayrımı:**
   - `vehicle_id → model_id → (brand_id, model_name)` ve `brand_id → brand_name` geçişli bağımlılıkları nedeniyle `brands`, `vehicle_models`, `vehicle_categories` ve `vehicles` ayrılmıştır. `vehicles` tablosunda `brand_id`, `brand_name`, `model_name` tutulmaz.
2. **Şehir → İlçe → İlan Ayrımı:**
   - `listing_id → district_id → (city_id, district_name)` ve `city_id → (city_name, plate_code)` geçişli bağımlılıkları nedeniyle `cities` ve `districts` ayrılmıştır. `listings` yalnızca `district_id` tutar.
3. **Kullanıcı → İlan Sahibi / Yönetici Ayrımı:**
   - `listing_id → owner_id → (first_name, last_name, email, phone, ...)` ve `moderation_id → admin_id → admin_name` geçişli bağımlılıkları nedeniyle tüm hesap bilgileri yalnızca `users` tablosunda tutulur.
4. **`moderation_history` Üzerindeki `action_type` Bağımlılığı:**
   - `action_type → (previous_status, new_status)` geçişli bağımlılığı tespit edilmiştir (`Restrict` daima `Unrestricted → Restricted`, `RemoveRestriction` daima `Restricted → Unrestricted`). Bu nedenle `previous_status` ve `new_status` sütunları kaldırılarak `moderation_history` 7 sütuna indirilmiştir.

> **Kontrollü Tekrar Notu (`listings.moderation_status` ↔ `moderation_history`):** `listings.moderation_status` alanı, yüksek trafikli ilan listeleme ve görünürlük sorgularında her ilan için `moderation_history` tablosunda son satırı aramaktan kaçınmak amacıyla bilinçli ve kontrollü bir özet durum olarak tutulmaktadır. Bu iki yapı arasındaki tutarlılık `sp_restrict_listing` / `sp_remove_listing_restriction` prosedürleri ile `trg_moderation_sync_on_history` ve `trg_moderation_sync_on_listings` constraint trigger'ları tarafından garanti altına alınmıştır.

---

## 5. Fonksiyonel Bağımlılıklar ve Aday Anahtarlar

| Tablo | Aday Anahtar(lar) | Temel Fonksiyonel Bağımlılıklar |
|---|---|---|
| `users` | `user_id`, `LOWER(BTRIM(email))` | `user_id → first_name, last_name, email, phone, password_hash, role, status, created_at, updated_at` |
| `brands` | `brand_id`, `tr_norm(name)` | `brand_id → name, is_active, created_at, updated_at` |
| `vehicle_models` | `model_id`, `(brand_id, tr_norm(name))` | `model_id → brand_id, name, is_active, created_at, updated_at` |
| `vehicle_categories` | `category_id`, `tr_norm(name)` | `category_id → name, is_active` |
| `vehicles` | `vehicle_id` | `vehicle_id → model_id, category_id, trim_level, model_year, mileage, fuel_type, transmission, body_type, color, vehicle_condition, engine_displacement_cc, engine_power_hp, drive_type, has_heavy_damage_record, created_at, updated_at` |
| `cities` | `city_id`, `tr_norm(name)`, `plate_code` | `city_id → name, plate_code` |
| `districts` | `district_id`, `(city_id, tr_norm(name))` | `district_id → city_id, name` |
| `listings` | `listing_id`, `vehicle_id` | `listing_id → owner_id, vehicle_id, district_id, title, description, price, status, moderation_status, is_exchange_available, has_warranty, created_at, updated_at, sold_at` |
| `favorites` | `(user_id, listing_id)` | `(user_id, listing_id) → created_at` |
| `listing_images` | `image_id`, `(listing_id, display_order)` | `image_id → listing_id, image_data, file_name, mime_type, display_order, created_at` |
| `moderation_history` | `moderation_id` | `moderation_id → listing_id, admin_id, action_type, reason, note, created_at` |

Her tabloda, tüm anahtar olmayan nitelikler yalnızca süper anahtarlara (aday anahtarlara) tam fonksiyonel bağımlıdır; kısmi veya geçişli bağımlılık bulunmadığından şema 3NF uyumludur.

---

## 6. Anomali Analizi

- **Ekleme Anomalisi (Insertion Anomaly):** Yeni bir marka, model, şehir, ilçe veya kullanıcı eklemek için aktif bir ilan kaydı gerekmez; her katalog ve kullanıcı bağımsız eklenir.
- **Güncelleme Anomalisi (Update Anomaly):** Bir kullanıcının telefon/ad değişikliği veya bir marka/model adının güncellenmesi yalnızca tek satırda yapılır; ilanlarda tekrarlı kopya olmadığı için tutarsızlık oluşmaz.
- **Silme Anomalisi (Deletion Anomaly):** Bir ilanın silinmesi satıcı hesabını, marka/model kataloğunu veya şehir/ilçe referanslarını silmez (`RESTRICT` koruması); yalnızca ilana bağımlı favori, fotoğraf ve moderasyon kayıtları temizlenir (`CASCADE`).

---

## 7. Nihai İlişkisel Şema Özeti (11 Tablo, 78 Sütun)

1. `users` (10)
2. `brands` (5)
3. `vehicle_models` (6)
4. `vehicle_categories` (3)
5. `vehicles` (17)
6. `cities` (3)
7. `districts` (3)
8. `listings` (14)
9. `favorites` (3)
10. `listing_images` (7)
11. `moderation_history` (7)

**Toplam:** `10 + 5 + 6 + 3 + 17 + 3 + 3 + 14 + 3 + 7 + 7 = 78 sütun`.
