# Gaziden — Faz 5 İki Oturumlu Eşzamanlılık Test Senaryoları ve Doğrulama Kaydı

> [!NOTE]
> **Doğrulama Durumu (PostgreSQL 18.1 — `gaziden_db` — `READ COMMITTED`):** Aşağıdaki 5 senaryonun tamamı iki bağımsız `psql` oturumu ile gerçek PostgreSQL 18.1 ortamında çalıştırılmış ve **5/5 PASS** olarak doğrulanmıştır.
> **Kapsam Sınırı:** Bu doğrulama yalnızca aşağıda belirtilen 5 senaryonun `READ COMMITTED` izolasyon seviyesindeki davranışını kanıtlar; sistemin tüm olası eşzamanlılık veya deadlock senaryolarından tamamen arındırıldığı yönünde genelleme yapılmaz.

## Ön Koşul: Windows `psql` Türkçe Karakter Kodlaması ve `CALL` Kuralları
- Windows PowerShell/CMD üzerinden etkileşimli `psql` oturumlarında Türkçe karakter içeren değerler (`'İkinci El'`, `'Önden Çekiş'`, `'Diğer'`, `'Üsküdar'` vb.) gönderilirken konsol kodlaması nedeniyle bozulma yaşanmaması için oturum öncesi şu komutlar uygulanmalıdır:
  ```powershell
  chcp 65001
  $env:PGCLIENTENCODING = "UTF8"
  ```
- PostgreSQL `CALL` ifadelerinde argüman olarak doğrudan alt sorgu (`(SELECT ...)`) kullanılamaz; dinamik değerler `DO $$ ... $$` bloğu içindeki PL/pgSQL değişkenleriyle veya istemci parametreleriyle geçirilmelidir.
- Moderasyon testlerinde `chk_moderation_history_reason_values` tarafından kabul edilen geçerli nedenler kullanılmalıdır (`'Yanıltıcı ilan bilgisi'`, `'Uygunsuz içerik'`, `'Mükerrer ilan'`, `'Hatalı fiyat veya araç bilgisi'`, `'Platform kurallarına aykırılık'`, `'Diğer'`).

---

## Senaryo A — Son Aktif Yönetici Koruması (`PASS`)
**Amaç:** `pg_advisory_xact_lock(740001)` serileştirmesinin son aktif yöneticiyi koruduğunu doğrulamak (`#100` ve `#101`).

| Adım | Oturum A | Oturum B | Gözlemlenen / Beklenen Sonuç |
|---|---|---|---|
| 1 | `BEGIN;` | `BEGIN;` | İki bağımsız `READ COMMITTED` transaction açılır. |
| 2 | `CALL sp_change_user_status(100, 101, 'Inactive');` | — | Oturum A `740001` kilidini alır, `#101` pasifleştirilir. |
| 3 | — | `CALL sp_change_user_status(101, 100, 'Inactive');` | Oturum B advisory lock üzerinde bloklanır. |
| 4 | `COMMIT;` | *(devam eder)* | Oturum B güncel durumu okuyarak işlemi reddeder (`P0001`). |
| 5 | `CALL sp_change_user_status(100, 101, 'Active');` | `ROLLBACK;` | Her iki yönetici tekrar `Active` duruma getirilir. |

---

## Senaryo B — Katalog Pasifleştirme ve İlan Oluşturma (`PASS`)
**Amaç:** `sp_create_listing` içindeki `FOR SHARE OF vm, b` kilidinin eşzamanlı `UPDATE vehicle_models SET is_active = FALSE` (`FOR NO KEY UPDATE`) ile doğru serileştiğini doğrulamak.

| Adım | Oturum A | Oturum B | Gözlemlenen / Beklenen Sonuç |
|---|---|---|---|
| 1 | `BEGIN;` | `BEGIN;` | İki oturum açılır. |
| 2 | `UPDATE vehicle_models SET is_active = FALSE WHERE model_id = 48;` | — | Model `48` (Volkswagen T-Roc) `FOR NO KEY UPDATE` ile kilitlenir. |
| 3 | — | Aşağıdaki tam `CALL sp_create_listing(...)` bloğu çalıştırılır. | Oturum B `FOR SHARE OF vm, b` kilidinde bloklanır. |
| 4 | `COMMIT;` | *(devam eder)* | Oturum B pasif modeli görür ve `P0001` ile reddedilir; toplam ilan `18` olarak korunur. |
| 5 | `UPDATE vehicle_models SET is_active = TRUE WHERE model_id = 48;` | `ROLLBACK;` | Model `48` tekrar aktif hale getirilir. |

```sql
-- Oturum B çalıştırılabilir çağrı örneği (tüm 27 parametre eksiksiz):
DO $$
DECLARE
    v_lid INTEGER;
    v_vid INTEGER;
    v_png BYTEA := decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==', 'base64');
BEGIN
    CALL sp_create_listing(
        1, 48, 1, 1, '1.5 TSI Life', 2023::SMALLINT, 18000,
        'Benzin', 'Otomatik', 'SUV', 'Beyaz', 'İkinci El',
        1498, 150, 'Önden Çekiş', FALSE,
        'Eşzamanlı Katalog Pasifleştirme Test İlanı',
        'Bu ilan yalnızca Senaryo B eşzamanlılık doğrulaması için kullanılmaktadır.',
        1650000.00, FALSE, TRUE,
        ARRAY[v_png], ARRAY['cover.png']::VARCHAR(255)[],
        ARRAY['image/png']::VARCHAR(50)[], ARRAY[1]::SMALLINT[],
        v_lid, v_vid
    );
END $$;
```

---

## Geçici Test İlanı Oluşturma ve Temizleme Yaklaşımı (Senaryo C, D, E İçin)
Seed kayıtlarını bozmamak için moderasyon, güncelleme ve fotoğraf silme senaryoları geçici bir ilan üzerinde (`sp_create_listing` ile 2 fotoğraflı oluşturularak — doğrulamada geçici ilan `#1070`, taşıt `#1072`, fotoğraflar `#35` ve `#36`) çalıştırılır ve test sonunda `CALL sp_delete_listing(100, <gecici_listing_id>);` ile tüm ilişkili kayıtlar (`listings`, `vehicles`, `listing_images`, `moderation_history`, `favorites`) sıfır artık kalacak şekilde temizlenir.

---

## Senaryo C — Eşzamanlı Moderasyon (`PASS`)
**Doğrulanan Senaryo:** Geçici ilan `#1070` üzerinde Oturum A (`Admin #100`) `CALL sp_restrict_listing(100, 1070, 'Uygunsuz içerik', 'Test kısıtlama', NULL);` çalıştırırken Oturum B (`Admin #101`) `CALL sp_restrict_listing(101, 1070, 'Mükerrer ilan', NULL, NULL);` ile bekledi. Oturum A commit ettiğinde Oturum B `P0001` (mükerrer Restrict) ile reddedildi; yalnızca `moderation_id = 13` olan tek `Restrict` kaydı oluştu.

---

## Senaryo D — Lost Update Koruması (`PASS`)
**Doğrulanan Senaryo:** Her iki oturum aynı `updated_at` değerini okudu (başlangıç fiyatı `925000.00` TL). Oturum A fiyatı `950000.00` TL olarak güncelleyip commit etti; Oturum B eski `updated_at` değeriyle fiyatı `975000.00` TL yapmaya çalıştığında **`SQLSTATE 40001`** ile reddedildi. Nihai fiyat `950000.00` TL olarak doğrulandı.

```sql
-- sp_update_listing çalıştırılabilir çağrı şablonu (30 parametre; subquery yok):
DO $$
DECLARE
    v_expected_ts TIMESTAMPTZ := '2026-12-14 09:00:00+00'; -- İlk okunan updated_at (veya NULL)
    v_new_ts      TIMESTAMPTZ;
BEGIN
    CALL sp_update_listing(
        1, 1070, v_expected_ts,
        39, 1, 17, '1.5 Blue dCi Touch', 2020::SMALLINT, 82000,
        'Dizel', 'Otomatik', 'Sedan', 'Gri', 'İkinci El',
        1461, 115, 'Önden Çekiş', FALSE,
        'Lost Update Test İlanı Güncel Başlık',
        'Bu ilan Senaryo D optimistic concurrency doğrulaması için güncellenmektedir.',
        950000.00, TRUE, FALSE,
        FALSE, NULL, NULL, NULL, NULL,
        TRUE, v_new_ts
    );
END $$;
```

---

## Senaryo E — Eşzamanlı Fotoğraf Silme ve Bütünlük (`PASS`)
**Doğrulanan Senaryo:** Geçici ilanın 2 fotoğrafından (`#35` kapak, `#36` ikinci fotoğraf) Oturum A `DELETE FROM listing_images WHERE image_id = 36;` çalıştırırken Oturum B `DELETE FROM listing_images WHERE image_id = 35;` ile üst `listings` satır kilidinde (`trg_listing_images_lock_parent`) bekledi. Oturum A commit etti; Oturum B devam edip `COMMIT;` aşamasında ertelenmiş `trg_listing_images_integrity` tarafından `P0001` ile reddedildi ve `#35` kapak fotoğrafı korundu.

---

## Test Sonrası Temizlik ve Başlangıç Verisi Doğrulaması
Geçici ilan `#1070` ve taşıt `#1072` `sp_delete_listing` ile silindikten sonra 11 tablonun tamamında toplam **177 başlangıç kaydı** eksiksiz korunmuştur (`users: 18`, `brands: 12`, `vehicle_models: 48`, `vehicle_categories: 1`, `vehicles: 18`, `cities: 7`, `districts: 26`, `listings: 18`, `favorites: 7`, `listing_images: 19`, `moderation_history: 3`). Testler nedeniyle identity sequence değerlerinin ilerlemesi ve geçici olarak güncellenen kayıtların `updated_at` değerlerinin değişmesi beklenen normal PostgreSQL davranışıdır.
