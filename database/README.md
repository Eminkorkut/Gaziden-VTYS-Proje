# Gaziden — PostgreSQL Veri Tabanı Kurulum ve Kullanım Kılavuzu (Faz 4)

## 1. Veri Tabanı Altyapısının Amacı
Bu klasör, Gaziden taşıt alım satım platformunun (BMT-311 VTYS) PostgreSQL üzerindeki fiziksel tablo şemasını, ilişkisel bütünlük kısıtlarını, indekslerini, tutarlı sentetik başlangıç verilerini ve Faz 4 bütünlük testlerini içerir.

## 2. Desteklenen ve Test Edilen PostgreSQL Sürümü
- **Hedef Sürüm:** PostgreSQL 15+ (geliştirme ortamında tespit edilen kurulu sürüm: **PostgreSQL 18.1**).
- Unicode `NORMALIZE(..., NFC)` ifadesi PostgreSQL 13 ve üzerini gerektirir.

## 3. Gerekli Ön Koşullar
- PostgreSQL Server (yerel servis veya erişilebilir geliştirme sunucusu)
- `psql` komut satırı aracı veya `pgAdmin 4`
- Yeni veri tabanı oluşturma ve DDL çalıştırma yetkisine sahip bir PostgreSQL kullanıcısı

> **Güvenlik Notu:** Bu dokümantasyonda ve repository'de hiçbir parola veya gerçek bağlantı bilgisi yer almaz. Parolayı `psql` isteminde etkileşimli olarak veya çalışma oturumunda `PGPASSWORD` ortam değişkeniyle veriniz.

## 4. PostgreSQL Kurulumunun Doğrulanması
```powershell
psql --version
pg_isready -h localhost -p 5432
```

## 5. `gaziden_db` Veri Tabanının Oluşturulması
Mevcut başka veri tabanlarını etkilemeden yalnızca Gaziden için UTF-8 kodlamalı boş bir veri tabanı oluşturun:
```powershell
psql -h localhost -p 5432 -U postgres -c "CREATE DATABASE gaziden_db WITH ENCODING 'UTF8';"
```

## 6. Script Çalıştırma Sırası

### A. Mevcut Faz 4 `gaziden_db` Üzerine Faz 5 Kurulumu (Artımlı)
Faz 4 (`01_schema.sql`, `02_constraints.sql`, `03_indexes.sql`, `07_seed_data.sql`) zaten yüklü ise veri tabanını silmeden yalnızca Faz 5 dosyalarını şu sırayla çalıştırın:

```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/04_views.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/05_procedures.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/06_triggers.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/08_report_queries.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase5_business_rule_tests.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase5_report_tests.sql
```

### B. Sıfırdan Tam Kurulum Sırası (Boş `gaziden_db` İçin)
1. `database/01_schema.sql` — 11 tablo, 78 sütun, 11 Primary Key, `COMMENT` tanımları
2. `database/02_constraints.sql` — 12 Foreign Key, 3 tablo-düzeyi `UNIQUE`, tüm `CHECK` kısıtları
3. `database/03_indexes.sql` — 6 metin normalizasyonlu `UNIQUE INDEX` ve 11 erişim indeksi
4. `database/04_views.sql` — 6 temel View (merkezi görünürlük, detay, istatistikler, kısıtlı ilanlar)
5. `database/05_procedures.sql` — 3 yetkilendirme yardımcısı ve 9 Stored Procedure
6. `database/06_triggers.sql` — 19 Trigger (12 BEFORE, 1 AFTER Row, 6 ertelenebilir Constraint Trigger)
7. `database/07_seed_data.sql` — Tutarlı sentetik başlangıç verisi (tek transaction içinde çalıştığı için Faz 5 ertelenebilir trigger'larıyla tam uyumludur) ve 10 identity sequence senkronizasyonu
8. `database/08_report_queries.sql` — 15 analitik rapor fonksiyonu (`fn_report_*`)
9. Doğrulama testleri: `phase4_integrity_tests.sql`, `phase5_business_rule_tests.sql`, `phase5_report_tests.sql` ve manuel iki oturumlu `phase5_concurrency_tests.md`

> **Tekrar Çalıştırma Davranışı:** Faz 4 DDL dosyaları (`01..03`, `07`) boş veri tabanında tek seferlik temiz kurulum içindir. Faz 5 programlama dosyaları (`04`, `05`, `06`, `08`) `CREATE OR REPLACE` / `DROP TRIGGER IF EXISTS` kullandığından mevcut `gaziden_db` üzerinde veri kaybı olmadan güncellenebilir.

## 7. `psql` Üzerinden Sıfırdan Kurulum
Repository kök dizininden (`Gaziden-VTYS-Proje`):
```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/01_schema.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/02_constraints.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/03_indexes.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/04_views.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/05_procedures.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/06_triggers.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/07_seed_data.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/08_report_queries.sql
```

## 8. `pgAdmin 4` Üzerinden Kurulum
1. `pgAdmin 4` ile sunucuya bağlanın ve `Databases → Create → Database...` üzerinden UTF-8 kodlamalı `gaziden_db` veri tabanını oluşturun.
2. `gaziden_db` üzerinde **Query Tool** açın.
3. Sırasıyla `01_schema.sql`, `02_constraints.sql`, `03_indexes.sql` ve `07_seed_data.sql` dosyalarını açıp çalıştırın.
   *(Not: `pgAdmin Query Tool` içinde `psql` meta-komutu olan `\set ON_ERROR_STOP on` satırını çalıştırmadan önce kaldırabilir veya dosya içeriğini `BEGIN;` satırından itibaren seçip yürütebilirsiniz.)*

## 9. Seed Veri Setinin Açıklaması
- **18 Kullanıcı:** Mevcut 7 sentetik kullanıcı + karşılıksız `OwnerId 13–22` için eklenen 10 sentetik satıcı (`#21` pasif hesap testi için `Inactive`) + 2. aktif yönetici (`#101`).
- **Katalog ve Konum:** 12 marka, 48 model, 1 kategori (`Otomobil`), 7 şehir, 26 ilçe.
- **18 Taşıt ve 18 İlan:** `Active/Unrestricted`, `Active/Restricted` (`#1011`), `Inactive` (`#1051`), `Sold` (`#1052`, sentetik `sold_at`), ve pasif kullanıcıya ait `Active` ilan (`#1015`) durumlarının tümünü kapsar.
- **7 Favori, 19 Temsili PNG Fotoğrafı (68 byte `BYTEA`), 3 Moderasyon Geçmişi Kaydı.**
- **Parola Alanı:** Seed kullanıcıları gerçek hash değil, kimlik doğrulamada kullanılamayacak `!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!` işaretçisini taşır (Faz 6'da yenilenecektir).

## 10. Testlerin Çalıştırılması ve Doğrulanmış Sonuçlar (PostgreSQL 18.1)
```powershell
# Windows konsolunda Türkçe karakterler için:
chcp 65001
$env:PGCLIENTENCODING = "UTF8"

psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase4_integrity_tests.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase5_business_rule_tests.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase5_report_tests.sql
```

**PostgreSQL 18.1 (`gaziden_db`, `READ COMMITTED`) Doğrulama Özeti:**
- `phase4_integrity_tests.sql`: **28 / 28 PASS**
- `phase5_business_rule_tests.sql`: **11 / 11 PASS**
- `phase5_report_tests.sql`: **15 / 15 PASS**
- `phase5_concurrency_tests.md` (iki bağımsız `psql` oturumu, Senaryo A–E): **5 / 5 PASS** *(yalnızca test edilen 5 senaryoyu ve `READ COMMITTED` kapsamını doğrular)*

Tüm otomatik SQL test scriptleri geçici mutasyonları `BEGIN ... ROLLBACK` içinde çalıştırır. Manuel eşzamanlılık testleri sonrasında geçici kayıtlar `sp_delete_listing` ile temizlenmiş ve toplam **177 başlangıç kaydı** korunmuştur (testlerden kaynaklanan sequence ilerlemeleri ve `updated_at` güncellemeleri beklenen normal davranıştır).

## 11. Türkçe Karakter ve Encoding Ayarları
Veri tabanı `UTF-8` kodlamalı olmalıdır. Marka, model, kategori, şehir ve ilçe benzersizlik indeksleri sunucu locale'inden bağımsız olarak `LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi'))` ifadesini kullanır; bu sayede `I/ı` ve `İ/i` eşleştirmesi `tr_TR`, `en_US` veya `C.UTF-8` ortamlarında aynı sonucu verir. Windows üzerinde etkileşimli `psql` komutlarında Türkçe karakter sorunlarını önlemek için `chcp 65001` ve `$env:PGCLIENTENCODING = "UTF8"` kullanılmalıdır.

## 12. Identity Sequence Yönetimi
`07_seed_data.sql` sabit başlangıç kimlikleri ekledikten sonra 10 identity tablosunun tamamı için `setval(pg_get_serial_sequence(...), MAX(id), true)` çağırır. Sonrasında eklenen yeni kayıtlar mevcut kimliklerle çakışmaz.

## 13. Bilinen Sınırlılıklar
- `listing_images.mime_type` sütunu yalnızca metin değerini denetler; ikili verinin gerçekten geçerli JPEG/PNG sihirli baytlarına (magic bytes) sahip olup olmadığı uygulama katmanında doğrulanmalıdır.
- Procedure'lere gönderilen `p_actor_user_id` parametresi tek başına gerçek kimlik doğrulaması sağlamaz; Faz 6'da doğrulanmış C# oturum bağlamından aktarılacaktır.

## 14. Faz 5–6.6 Durumu ve Entegrasyon Özeti
- **Faz 5 Tamamlananlar:** `04_views.sql` (6 View), `05_procedures.sql` (3 yardımcı fonksiyon + 9 Stored Procedure), `06_triggers.sql` (19 Trigger: 12 BEFORE, 1 AFTER Row, 6 Constraint Trigger), `08_report_queries.sql` (15 `fn_report_*` rapor fonksiyonu), 54/54 otomatik + 5/5 eşzamanlılık doğrulaması.
- **Faz 6.2 Tamamlananlar:** `Npgsql 8.0.9`, `DatabaseConfig`, `DbConnectionFactory` (`NpgsqlDataSource`), `PostgresErrorTranslator`, `PasswordHasher` (PBKDF2-HMAC-SHA256 600k), `AppServiceContainer`, `database/setup/01_application_role.sql` (`gaziden_app`, **7/7 PASS**), native `--db-smoke-test` (**8/8 PASS**).
- **Faz 6.3–6.5 Tamamlananlar:** Gerçek kimlik doğrulama ve oturum yönetimi (`LoginForm`, `RegisterForm`, `SessionManager`), tüm standart kullanıcı ekranları (`MainForm`, `HomeControl`, `ListingDetailForm`, `CreateListingForm`, `EditListingForm`, `MyListingsControl`, `FavoritesControl`, `ProfileControl` — **8/8 PASS** `test_standard_user_regression.ps1`) ve tüm yönetici ekranları (`AdminForm`, `AdminDashboardControl`, `UserManagementControl`, `ListingManagementControl`, `VehicleManagementControl`, `ReportsControl` 15/15 rapor — **7/7 PASS** `test_admin_regression.ps1`).
- **Faz 6.6 Tamamlananlar (PostgreSQL 18.1 Doğrulandı):** Tüm `Data/Mock/` ve `Services/Reports/` Mock bileşenleri ile önizleme modu kodları kaldırıldı; tüm uygulama yalnızca PostgreSQL servisleri üzerinden çalışmaktadır. `test_full_regression.ps1` canlı doğrulaması **Standart Kullanıcı 8/8 PASS + Admin 7/7 PASS** (`46,94 s`, `ExitCode = 0`) ve Mock temizliği sonrası manuel WinForms kontrolleriyle onaylanmıştır.

## 15. C# Uygulama Entegrasyonu ve Tam Platform Regresyonu
Tüm standart kullanıcı ve yönetici ekranları canlı `gaziden_db` (`gaziden_app`) altyapısına bağlıdır. Tam platform (Standart Kullanıcı + Admin) regresyon testi tek komutla çalıştırılabilir:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_full_regression.ps1 -Configuration Release -AllowWrite
```

*(Not: Canlı seed verilerini korumak amacıyla **pasif kategori testi** ve **son aktif Admin koruma testi** canlı smoke paketlerinde bilinçli olarak `SKIPPED` bırakılmıştır; son aktif Admin kuralı Faz 5 SQL + eşzamanlı `psql` testleriyle doğrulanmıştır.)*
