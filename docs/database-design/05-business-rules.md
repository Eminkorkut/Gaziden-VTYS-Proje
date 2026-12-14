# Gaziden — İş Kuralları ve Katman Sorumluluk Ayrımı (Faz 5)

## 1. Kullanıcı İş Kuralları
- **Aktif Hesap Şartı:** Tüm yazma işlemleri için `users.status = 'Active'` zorunludur (`fn_assert_active_user`).
- **Yönetici Yetkisi:** Kullanıcı CRUD, rol/durum değişikliği, moderasyon ve katalog yönetimi yalnızca `role = 'Admin' AND status = 'Active'` hesaplarca yapılabilir (`fn_assert_active_admin`).
- **Son Aktif Yönetici Koruması:** Sistemde en az 1 aktif `Admin` kalmalıdır; yönetici kendi rolünü değiştiremez, kendi hesabını pasifleştiremez veya silemez. Hem procedure'ler hem `trg_users_last_active_admin_guard` aynı `pg_advisory_xact_lock(740001)` kilidiyle bunu garanti eder.
- **Pasifleştirme Davranışı:** Kullanıcı `Inactive` yapıldığında ilanları ve favorileri silinmez; yalnızca `vw_visible_listings` üzerinden kamusal görünürlükten düşer. Hesap tekrar `Active` yapılırsa diğer koşullar sağlanıyorsa ilanlar yeniden görünür.
- **Güvenli Silme:** İlanı (`listings.owner_id`, `RESTRICT`) veya moderasyon geçmişi (`moderation_history.admin_id`, `RESTRICT`) bulunan kullanıcı fiziksel silinemez; silinebilen kullanıcının favorileri `CASCADE` ile temizlenir.

## 2. İlan ve Araç İş Kuralları
- **1:1 Atomik Yaşam Döngüsü:** Her yeni ilan bir `vehicles` kaydı, bir `listings` kaydı ve 1–10 `listing_images` kaydıyla atomik oluşur (`sp_create_listing`). İlan silindiğinde ilişkili `vehicles` kaydı da silinir (`sp_delete_listing`). Transaction sonunda sahipsiz taşıt bırakılamaz (`trg_vehicle_require_listing`, `trg_listing_delete_require_vehicle_cleanup`).
- **Değişmez Alanlar:** `owner_id`, `vehicle_id`, `created_at` güncelleme yoluyla değiştirilemez (`trg_listing_status_transition`, `fn_set_updated_at`).
- **Durum Geçişleri:** `Active ↔ Inactive`, `Active → Sold`, `Inactive → Sold`. `Sold` terminaldir (düzenlenemez, durumu geri alınamaz, kısıtlanamaz); `sold_at` otomatik atanır ve no-op çağrılarda korunur. Kısıtlanmış (`Restricted`) `Inactive` ilan `Active` yapılamaz.
- **Dinamik Model Yılı:** `1950 <= model_year <= EXTRACT(YEAR FROM CURRENT_DATE)` (`trg_vehicle_model_year`).

## 3. Katalog Kuralları
- Yeni ilan oluştururken seçilen marka, model ve kategori aktif (`is_active = TRUE`) olmalıdır (`FOR KEY SHARE` kilidiyle eşzamanlı pasifleştirme korunur).
- İlan düzenlerken mevcut pasif model/kategori korunabilir; ancak yeni seçim olarak pasif kayıt seçilemez (`sp_update_listing`).
- Kullanılmış modelin bağlı olduğu `brand_id` değiştirilemez (`trg_vehicle_model_brand_change_guard`).
- Marka/model pasifleştirilmesi mevcut ilanların kamusal görünürlüğünü tek başına kapatmaz.

## 4. Merkezi Görünürlük, Fotoğraf ve Moderasyon Bütünlüğü
- **Görünürlük (`vw_visible_listings`):** `listings.status = 'Active' AND listings.moderation_status = 'Unrestricted' AND users.status = 'Active'`.
- **Fotoğraf Bütünlüğü:** Her ilanda 1–10 fotoğraf ve `display_order = 1` kapak fotoğrafı bulunmalıdır (ertelenmiş `trg_listing_images_integrity` + `trg_listings_require_images` + ebeveyn satır kilidi `trg_listing_images_lock_parent`). Fotoğraf başka ilana taşınamaz.
- **Moderasyon Bütünlüğü:** `moderation_history` değiştirilemez (`UPDATE` yasak, doğrudan `DELETE` yasak — yalnızca ilan CASCADE silmesinde izinli). Ardışık `Restrict` veya ardışık `RemoveRestriction` yasaktır; ilk işlem `RemoveRestriction` olamaz. `listings.moderation_status` ile son geçmiş kaydı (`created_at DESC, moderation_id DESC`) commit anında senkronize olmalıdır.

## 5. Veri Tabanı vs C# Sorumluluk Ayrımı
| Sorumluluk | PostgreSQL (Faz 4–5) | C# / Npgsql (Faz 6) |
|---|---|---|
| Gerçek kimlik doğrulama ve parola hash doğrulaması | Sadece `password_hash` boş olamaz CHECK | BCrypt/Argon2id/PBKDF2 doğrulama ve oturum üretimi |
| İkili JPEG/PNG dosya imzası (magic bytes) | Sadece `mime_type` ve `≤10 MiB` CHECK | Dosya başlığı ve görüntü boyutlandırma doğrulaması |
| `actor_user_id` güvenilirliği | Aktiflik/rol/sahiplik doğrulaması | Doğrulanmış oturum bağlamından güvenli aktarım |
| Atomik CRUD, 1:1 bütünlük, son admin, moderasyon, raporlar | Stored Procedure, Trigger, View, `fn_report_*` | `CALL` / `SELECT` çağrıları ve transaction yönetimi |
