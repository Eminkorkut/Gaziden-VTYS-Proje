# Gaziden — Trigger'lar, Transaction ve Eşzamanlılık Mimarisi (Faz 5)

Tüm trigger fonksiyonları ve trigger tanımları [06_triggers.sql](file:///c:/Users/memin/source/repos/Gaziden-VTYS-Proje/database/06_triggers.sql) dosyasındadır.

---

## 1. Trigger Envanteri (Toplam 19 Trigger: 12 `BEFORE`, 1 `AFTER` Row, 6 `CONSTRAINT`)

| # | Trigger Adı | Tablo | Zamanlama / Olay | Kapsam / Tür | Görev |
|---|---|---|---|---|---|
| 1 | `trg_users_updated_at` | `users` | `BEFORE UPDATE` | Row | `created_at` koruma + `clock_timestamp()` ile `updated_at` |
| 2 | `trg_brands_updated_at` | `brands` | `BEFORE UPDATE` | Row | `created_at` koruma + `updated_at` |
| 3 | `trg_models_updated_at` | `vehicle_models` | `BEFORE UPDATE` | Row | `created_at` koruma + `updated_at` |
| 4 | `trg_vehicles_updated_at` | `vehicles` | `BEFORE UPDATE` | Row | `created_at` koruma + `updated_at` |
| 5 | `trg_listings_updated_at` | `listings` | `BEFORE UPDATE` | Row | `created_at` koruma + `updated_at` |
| 6 | `trg_listing_status_transition` | `listings` | `BEFORE UPDATE` | Row | `owner_id`/`vehicle_id` değişmezlik, `Sold` kilidi, kısıtlı→Active engeli, `sold_at` |
| 7 | `trg_vehicle_model_year` | `vehicles` | `BEFORE INSERT OR UPDATE OF model_year` | Row | `1950 <= model_year <= güncel yıl` |
| 8 | `trg_vehicle_model_brand_change_guard` | `vehicle_models` | `BEFORE UPDATE OF brand_id` | Row | Kullanılmış modelin başka markaya taşınmasını engelleme |
| 9 | `trg_users_admin_lock_stmt` | `users` | `BEFORE UPDATE OF role, status OR DELETE` | **Statement** | Satır kilidi alınmadan önce `pg_advisory_xact_lock(740001)` alarak AB-BA deadlock'u önler |
| 10 | `trg_users_last_active_admin_guard` | `users` | `BEFORE UPDATE OF role, status OR DELETE` | Row | Doğrudan SQL dahil son aktif admin koruması |
| 11 | `trg_listing_images_lock_parent` | `listing_images` | `BEFORE UPDATE OR DELETE` | Row | Fotoğraf taşımayı engelleme + üst `listings` satırını `FOR UPDATE` kilitleme |
| 12 | `trg_moderation_history_dml_guard` | `moderation_history` | `BEFORE UPDATE OR DELETE` | Row | `UPDATE` yasak, doğrudan `DELETE` yasak (ilan CASCADE silmesi hariç) |
| 13 | `trg_moderation_history_sequence_guard` | `moderation_history` | `AFTER INSERT` | Row (Anlık) | CHECK kısıtlarından sonra `listings` satırını kilitleyip ardışık tekrar / ilk `RemoveRestriction` kontrolü yapar |
| 14 | `trg_listing_images_integrity` | `listing_images` | `AFTER INSERT OR UPDATE OR DELETE` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | Transaction sonunda 1–10 fotoğraf + `display_order=1` kapak garantisi |
| 15 | `trg_listings_require_images` | `listings` | `AFTER INSERT` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | Fotoğrafsız ilan oluşturmayı engelleme |
| 16 | `trg_vehicle_require_listing` | `vehicles` | `AFTER INSERT` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | İlan bağlanmamış sahipsiz `vehicles` kaydını engelleme |
| 17 | `trg_listing_delete_require_vehicle_cleanup` | `listings` | `AFTER DELETE OR UPDATE OF vehicle_id` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | İlan silindikten sonra sahipsiz `vehicles` kalmasını engelleme |
| 18 | `trg_moderation_sync_on_history` | `moderation_history` | `AFTER INSERT` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | `moderation_history` eklemesinde `listings.moderation_status` tutarlılığını doğrular |
| 19 | `trg_moderation_sync_on_listings` | `listings` | `AFTER INSERT OR UPDATE OF moderation_status` | Constraint (`DEFERRABLE INITIALLY DEFERRED`) | `listings.moderation_status` değişikliğinde `moderation_history` tutarlılığını doğrular |

---

## 2. `clock_timestamp()` Tercihi
`CURRENT_TIMESTAMP` ve `statement_timestamp()` bir transaction (veya ifade) boyunca sabit kalır. İki ardışık güncellemede `updated_at` alanının mutlaka ilerleyebilmesi ve optimistic concurrency token'ının ayırt edici olabilmesi için `fn_set_updated_at` içinde `GREATEST(clock_timestamp(), COALESCE(OLD.updated_at + INTERVAL '1 microsecond', clock_timestamp()))` kullanılmıştır.

*(Bilinen Sınırlılık: Zaman damgası tabanlı token, özel bir tam sayı `version` sütununa göre saat geri sıçramalarına karşı daha hassastır; mevcut Faz 4 şemasının 78 sütunluk sözleşmesini korumak adına ek `version` sütunu eklenmemiştir.)*

---

## 3. Advisory Lock, Kilit Sıralaması ve İzolasyon Seviyesi Analizi
- **Ortak Kilit Anahtarı:** `740001` (`pg_advisory_xact_lock(740001)`).
- **AB-BA Deadlock Önleme:** PostgreSQL'de satır düzeyindeki `BEFORE UPDATE/DELETE` trigger'ları, hedef satır kilitlendikten *sonra* çalışır. Eğer advisory lock satır trigger'ında alınsaydı, bir procedure (`advisory_lock → row_lock`) ile doğrudan SQL (`row_lock → advisory_lock`) arasında AB-BA deadlock (`40P01`) doğabilirdi. Bu riski gidermek için `trg_users_admin_lock_stmt` (`BEFORE UPDATE OF role, status OR DELETE ON users FOR EACH STATEMENT`) eklenmiştir; böylece doğrudan SQL de herhangi bir `users` satırı kilitlenmeden **önce** `pg_advisory_xact_lock(740001)` alır ve tüm yollar aynı katı sırayı izler: **`advisory_lock(740001) → users satır kilidi`**.
- **Row-Level Kilit Seçimi (`FOR SHARE` vs `FOR KEY SHARE`):**
  - `users` (`status`, `role`) ve katalog (`brands.is_active`, `vehicle_models.is_active`, `vehicle_categories.is_active`) anahtar olmayan sütunlar olduğundan `UPDATE` işlemleri yalnızca `FOR NO KEY UPDATE` alır; bu kilit `FOR KEY SHARE` ile çakışmaz. Bu nedenle `fn_assert_active_user`, `sp_create_listing` ve `sp_update_listing` içinde bu tablolar **`FOR SHARE`** ile kilitlenir.
  - `districts` tablosunda aktiflik sütunu olmadığından yalnızca silme/PK değişikliğine karşı `FOR KEY SHARE` yeterlidir.
- **Desteklenen İzolasyon Seviyeleri (Son Aktif Yönetici Koruması):**
  - **`READ COMMITTED` (Varsayılan — DESTEKLENİR ve GÜVENLİDİR):** Advisory lock serbest bırakıldıktan sonra çalışan `SELECT COUNT(*)` taze statement snapshot'ı ile commit edilmiş son durumu görür.
  - **`SERIALIZABLE` (DESTEKLENİR ve GÜVENLİDİR):** PostgreSQL SSI (Serializable Snapshot Isolation) rw-antidependency döngüsünü tespit ederek çakışan ikinci işlemi `40001` ile geri çevirir.
  - **`REPEATABLE READ` (DESTEKLENMEZ):** Transaction'ın ilk snapshot'ını kilit bekledikten sonra da koruduğu için, eşzamanlı iki `REPEATABLE READ` yönetici işleminde `SELECT COUNT(*)` eski sayımı görebilir (Write Skew). Yönetici rol/durum/silme işlemleri `READ COMMITTED` (veya `SERIALIZABLE`) izolasyon seviyesinde çalıştırılmalıdır.

## 4. Ertelenebilir (Deferrable) Kontroller ve Faz 4 Regresyon Analizi
`DEFERRABLE INITIALLY DEFERRED` constraint trigger'ları (`listing_images`, `vehicles↔listings`, `moderation_history↔listings`), çok adımlı işlemlerin ara durumlarına izin verip `COMMIT` (veya `SET CONSTRAINTS ... IMMEDIATE`) anında tam bütünlüğü doğrular.

- **Faz 4 Regresyon Uyumluluğu (`phase4_integrity_tests.sql`):**
  1. `phase4_integrity_tests.sql` içinde doğrudan oluşturulan sahipsiz taşıt (`v_vehicle_id_2`), ilan silme sonrası kalan `v_vehicle_id_1`, fotoğrafsız ilan ara adımı ve `listings.moderation_status` güncellenmeden eklenen `moderation_history` satırı ertelenmiş constraint trigger kapsamındadır; script `ROLLBACK;` ile sonlandığı ve `SET CONSTRAINTS IMMEDIATE` çağırmadığı için bu ertelenmiş kontroller Faz 4 test akışında tetiklenmez. *(Not: Bu durum, Faz 4 scriptinin ertelenmiş Faz 5 kurallarını doğruladığı anlamına gelmez; ertelenmiş kurallar `phase5_business_rule_tests.sql` içinde `SET CONSTRAINTS ... IMMEDIATE` ile ayrıca doğrulanır.)*
  2. Faz 4 Test `6.3a` ve `6.3b` (`moderation_history` üzerinde geçersiz `CHECK` denemeleri) öncesinde aynı ilana bir `Restrict` satırı eklenmiş olduğundan, ardışık `Restrict` denetimi `BEFORE INSERT` yerine anlık **`AFTER INSERT`** (`trg_moderation_history_sequence_guard`) olarak konumlandırılmıştır. Böylece PostgreSQL tablo `CHECK` kısıtları (`23514`) önce çalışır, ardından geçerli satırlar için sıra kuralı (`P0001`) anında denetlenir.

## 5. PostgreSQL 18.1 Canlı Doğrulama Özeti (`READ COMMITTED`)
- **Otomatik Testler:** `phase4_integrity_tests.sql` (**28/28 PASS**), `phase5_business_rule_tests.sql` (**11/11 PASS**), `phase5_report_tests.sql` (**15/15 PASS**) → **54/54 PASS**.
- **İki Oturumlu Manuel Eşzamanlılık Testleri:** `phase5_concurrency_tests.md` Senaryo A–E (**5/5 PASS**, `READ COMMITTED`). Bu sonuçlar yalnızca test edilen 5 senaryoyu doğrular; tüm olası eşzamanlılık/deadlock durumlarına genellenmez.
