# Gaziden — Stored Procedure ve Yardımcı Fonksiyon Sözleşmeleri (Faz 5)

Tüm prosedürler [05_procedures.sql](file:///c:/Users/memin/source/repos/Gaziden-VTYS-Proje/database/05_procedures.sql) dosyasındadır. Hiçbir prosedür kendi içinde `COMMIT` veya `ROLLBACK` yapmaz; transaction sınırı çağıran istemci (Faz 6 Npgsql) tarafından yönetilir.

---

## 1. Merkezi Yetkilendirme Yardımcıları
- **`fn_assert_active_user(p_user_id INTEGER) RETURNS VARCHAR`:** Kullanıcıyı `FOR SHARE` ile kilitler (anahtar olmayan `status`/`role` üzerindeki `FOR NO KEY UPDATE` yarışına karşı), mevcut ve `Active` olduğunu doğrular, rolünü döndürür (`P0001`).
- **`fn_assert_active_admin(p_admin_user_id INTEGER) RETURNS VOID`:** `fn_assert_active_user` çağırır ve `role = 'Admin'` değilse `42501` fırlatır.
- **`fn_assert_listing_owner(p_actor_user_id INTEGER, p_listing_id INTEGER, p_allow_admin BOOLEAN DEFAULT FALSE) RETURNS VARCHAR`:** Aktif kullanıcıyı ve ilan sahipliğini (veya `p_allow_admin = TRUE` ise aktif Admin yetkisini) doğrular (`42501`/`P0001`).

---

## 2. Stored Procedure Envanteri (9 Procedure)

| # | Procedure | Yetki | Değiştirilen Tablolar | Kilitleme Stratejisi | OUT Parametreleri |
|---|---|---|---|---|---|
| 1 | `sp_create_listing` | Aktif `User`/`Admin` | `vehicles`, `listings`, `listing_images` | `users`, `vehicle_models`, `brands`, `vehicle_categories` (`FOR SHARE`); `districts` (`FOR KEY SHARE`) | `o_listing_id`, `o_vehicle_id` |
| 2 | `sp_update_listing` | Sahibi veya Aktif `Admin` | `vehicles`, `listings`, `listing_images` (opsiyonel) | `listings`, `vehicles` (`FOR UPDATE`); katalog (`FOR SHARE`); `districts` (`FOR KEY SHARE`) + `p_expected_updated_at` (`40001`) | `o_updated_at` |
| 3 | `sp_delete_listing` | Sahibi veya Aktif `Admin` | `listings` (CASCADE: `favorites`, `listing_images`, `moderation_history`), `vehicles` | `listings` (`FOR UPDATE`) | — |
| 4 | `sp_change_listing_status` | Yalnızca İlan Sahibi | `listings` | `listings` (`FOR UPDATE`) | — |
| 5 | `sp_change_user_role` | Aktif `Admin` | `users` | `pg_advisory_xact_lock(740001)` + hedef `users` (`FOR UPDATE`) | — |
| 6 | `sp_change_user_status` | Aktif `Admin` | `users` | `pg_advisory_xact_lock(740001)` + hedef `users` (`FOR UPDATE`) | — |
| 7 | `sp_restrict_listing` | Aktif `Admin` | `listings`, `moderation_history` | `listings` (`FOR UPDATE`) | `o_moderation_id` |
| 8 | `sp_remove_listing_restriction` | Aktif `Admin` | `listings`, `moderation_history` | `listings` (`FOR UPDATE`) | `o_moderation_id` |
| 9 | `sp_delete_user` | Aktif `Admin` | `users` (CASCADE: `favorites`) | `pg_advisory_xact_lock(740001)` + hedef `users` (`FOR UPDATE`) | — |

---

## 3. Fotoğraf Koleksiyonu ve `OUT` Parametre Sözleşmesi (`sp_create_listing` / `sp_update_listing` / `sp_remove_listing_restriction`)
- **PostgreSQL 18.1 `OUT` Kuralı:** `OUT` parametresi `DEFAULT` değerli bir `IN` parametresinden sonra gelemez (`procedure OUT parameters cannot appear after one with a default value`). Bu nedenle `OUT` parametresi bulunan tüm procedure'lerde (`sp_create_listing`, `sp_update_listing`, `sp_restrict_listing`, `sp_remove_listing_restriction`) `IN` parametreleri `DEFAULT` olmadan tanımlanır; isteğe bağlı değerler için `NULL` geçirilebilir (`sp_update_listing` içinde `COALESCE(p_replace_images, FALSE)` ve `COALESCE(p_check_concurrency, TRUE)` uygulanır).
- **Fotoğraf Paralel Dizileri** (Npgsql `NpgsqlDbType.Array` ile doğrudan uyumlu, Base64 şişirmesi olmadan):
  - `p_image_data BYTEA[]`
  - `p_image_file_names VARCHAR(255)[]`
  - `p_image_mime_types VARCHAR(50)[]`
  - `p_image_display_orders SMALLINT[]`
  - Kurallar: 4 dizi eşit uzunlukta ve `1..10` elemanlı olmalı; `p_image_display_orders` mutlaka `1` (kapak) içermelidir.

## 4. Örnek Çağrılar
> **PostgreSQL `CALL` Notu:** `CALL` argümanları içinde doğrudan alt sorgu (`(SELECT ...)`) kullanılamaz; dinamik değerler PL/pgSQL değişkenleriyle (`DO $$ ... $$`) veya Npgsql parametreleriyle geçirilmelidir.

```sql
-- İlan oluşturma (27 parametre: 25 IN + 2 OUT)
CALL sp_create_listing(
    1, 45, 1, 1, '1.5 TSI Life', 2023::SMALLINT, 22000,
    'Benzin', 'Otomatik', 'Hatchback', 'Beyaz', 'İkinci El',
    1498, 150, 'Önden Çekiş', FALSE,
    'Temiz Bakımlı Volkswagen Golf 1.5 TSI',
    'Yetkili servis bakımlı, hatasız ve yedek anahtarlı araçtır.',
    1450000.00, FALSE, TRUE,
    ARRAY[decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64')],
    ARRAY['cover.png']::VARCHAR(255)[],
    ARRAY['image/png']::VARCHAR(50)[],
    ARRAY[1]::SMALLINT[],
    NULL, NULL
);

-- Kısıtlama ve kaldırma (geçerli CHECK nedeni ile)
CALL sp_restrict_listing(100, 1002, 'Uygunsuz içerik', 'İlan metni kurallara aykırı.', NULL);
CALL sp_remove_listing_restriction(100, 1002, 'İlan metni düzeltildi.', NULL);

-- Durum değişikliği ve güvenli kullanıcı silme
CALL sp_change_listing_status(1, 1001, 'Inactive');
CALL sp_delete_user(100, 50);
```

## 5. Hata Kodları Özeti
- `42501` (`insufficient_privilege`): Yetkisiz rol (Admin gerektiren işlemde `User`) veya yetkisiz ilan sahipliği.
- `40001` (`serialization_failure`): `sp_update_listing` optimistic concurrency çakışması (`p_expected_updated_at` uyuşmazlığı).
- `23001` (`restrict_violation`): `sp_delete_user` sırasında ilanı veya moderasyon geçmişi bulunan kullanıcı.
- `23505` / `23514` / `23503`: Faz 4 tablo kısıt ihlalleri.
- `P0001` (`raise_exception`): İş kuralı ihlalleri (pasif kullanıcı/katalog, `Sold` kilidi, son aktif admin, mükerrer moderasyon, eksik kapak fotoğrafı vb.).
