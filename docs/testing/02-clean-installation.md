# GAZİDEN — Faz 7.2: Temiz Veritabanı Kurulumu ve Tekrarlanabilirlik Doğrulaması

**Tarih:** 2026-12-16  
**Kapsam:** Mevcut `gaziden_db` veritabanına ve ortak `gaziden_app` rolünün parolasına/yetkilerine dokunmadan, izole bir `gaziden_test` veritabanının sıfırdan tekrarlanabilir şekilde kurulması ve doğrulanması.

---

## 1. SQL Kurulum Sırası ve Bağımlılık Zinciri

| Sıra | Dosya | Bağımlılıklar | Oluşturulan Nesneler |
|---:|---|---|---|
| 1 | `database/01_schema.sql` | Boş `UTF8` veritabanı | 11 tablo, 78 sütun, 11 Primary Key |
| 2 | `database/02_constraints.sql` | `01_schema.sql` | 12 Foreign Key (`8 RESTRICT`, `4 CASCADE`), 45 CHECK, 3 UNIQUE |
| 3 | `database/03_indexes.sql` | `01_schema.sql` | 17 indeks (6 Türkçe normalizasyonlu UNIQUE ifade + 11 performans) |
| 4 | `database/04_views.sql` | `01_schema.sql`, `02_constraints.sql` | 6 View (`vw_visible_listings` … `vw_restricted_listings`) |
| 5 | `database/05_procedures.sql` | `01_schema.sql`, `02_constraints.sql` | 3 yardımcı fonksiyon + 9 Stored Procedure |
| 6 | `database/06_triggers.sql` | `01_schema.sql`, `05_procedures.sql` | 12 Trigger fonksiyonu + 19 Trigger |
| 7 | `database/07_seed_data.sql` | `01_schema.sql` – `06_triggers.sql` | 177 başlangıç kaydı + 10 identity sequence senkronizasyonu |
| 8 | `database/08_report_queries.sql` | `01_schema.sql`, `04_views.sql` | 1 kapsam yardımcısı + 15 analitik rapor fonksiyonu |
| 9 | `database/setup/01_application_role.sql` *(izole kapsam)* | `01_schema.sql` – `08_report_queries.sql` | `gaziden_app` rol doğrulaması + yalnızca hedef test DB üzerinde en az yetki `GRANT`/`REVOKE` |

### Bağımlılık İnceleme Bulgusu
- `database/01_schema.sql` – `08_report_queries.sql` ve `database/tests/phase4_integrity_tests.sql`, `phase5_business_rule_tests.sql`, `phase5_report_tests.sql` dosyaları veritabanı adından bağımsızdır; doğrudan `gaziden_test` üzerinde çalışır.
- `database/setup/01_application_role.sql` içindeki 96–97. satırlar (`ON DATABASE gaziden_db`) üretim veritabanı adını sabit içerdiğinden, `install_clean_database.ps1` mevcut `01_application_role.sql` dosyasını değiştirmeden bellek içi geçici kopyasında yalnızca `ON DATABASE gaziden_db` ifadesini `ON DATABASE "<TargetDatabase>"` ile sınırlar ve `current_database() = '<TargetDatabase>' AND current_database() <> 'gaziden_db'` güvenlik assertion'ı ekler.

---

## 2. Yanlış Veritabanı ve Rol Güvenlik Korumaları (`install_clean_database.ps1`)

[database/setup/install_clean_database.ps1](../../database/setup/install_clean_database.ps1) aşağıdaki çok katmanlı korumaları uygular:

1. **Korumalı Veritabanı Kara Listesi:** `gaziden_db`, `postgres`, `template0`, `template1` hedefleri `-Recreate` verilse dahi kesin olarak reddedilir (`ExitCode = 1`).
2. **İzole Adlandırma Zorunluluğu:** Hedef veritabanı adı `^[a-z][a-z0-9_]{2,62}$` biçiminde olmalı ve `test`, `clean` veya `sandbox` içermelidir (varsayılan: `gaziden_test`).
3. **Opt-in Yeniden Oluşturma (`-Recreate`):** Hedef test veritabanı zaten varsa `-Recreate` açıkça verilmeden silinmez.
4. **Çift Oturum Doğrulaması:** Hem PowerShell adımında hem de geçici rol SQL bloğunda `SELECT current_database()` kontrol edilerek `gaziden_db` üzerinde yanlışlıkla işlem yapılması engellenir.
5. **Ortak `gaziden_app` Koruması:** Mevcut `gaziden_app` rolünün parolası, küme düzeyi bayrakları (`ALTER ROLE`) ve `gaziden_db` üzerindeki yetkileri asla değiştirilmez.
6. **Parolasız Tasarım:** Script içinde veya komut satırı argümanlarında parola yer almaz (`psql` etkileşimli parola istemi, `.pgpass` veya oturum içi `PGPASSWORD` kullanılır).

---

## 3. Canlı Doğrulama Adımları (Kullanıcı Tarafından Çalıştırılacak)

### Adım 1 — İzole `gaziden_test` Kurulumu, Envanter Doğrulaması ve Faz 4/5 SQL Testleri

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\install_clean_database.ps1 -TargetDatabase gaziden_test -Recreate -RunSqlTests
```

Beklenen çıktılar:
- `01_schema.sql` → `08_report_queries.sql` + izole `01_application_role.sql`: tüm adımlar `PASS`
- `ENVANTER PASS: Tables=11, Views=6, Procedures=9, Triggers=19, Reports=15, SeedRows=177`
- `phase4_integrity_tests.sql`: `28/28 PASS`
- `phase5_business_rule_tests.sql`: `11/11 PASS`
- `phase5_report_tests.sql`: `15/15 PASS`
- `TEMIZ VERITABANI KURULUMU: PASS (gaziden_test)` (`ExitCode = 0`)

### Adım 2 — `gaziden_test` Üzerinde Bağlantı ve Güvenli Seed Parola Atama Doğrulaması

Mevcut oturumdaki `GAZIDEN_DB_CONN` değerini kalıcı olarak bozmadan yalnızca `gaziden_test` için geçici bir alt kabukta doğrulayın:

```powershell
# 1. Geçici olarak gaziden_test bağlantısını ayarla (mevcut gaziden_app parolanızla)
$origConn = $env:GAZIDEN_DB_CONN
$env:GAZIDEN_DB_CONN = $origConn -replace 'Database=gaziden_db', 'Database=gaziden_test'

# 2. Native bağlantı smoke testi (gaziden_test / gaziden_app)
powershell -ExecutionPolicy Bypass -File database\setup\test_connection_smoke.ps1 -Configuration Release

# 3. Seed hesabına güvenli parola atama testi (örnek: kullanici@example.com)
powershell -ExecutionPolicy Bypass -File database\setup\provision_seed_password.ps1 -Configuration Release

# 4. Orijinal gaziden_db bağlantısını geri yükle
$env:GAZIDEN_DB_CONN = $origConn
```

### Adım 3 — Test Sonrası `gaziden_test` Temizliği (İsteğe Bağlı)

```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d postgres -c "DROP DATABASE IF EXISTS gaziden_test;"
```

---

## 4. Uygulanan Düzeltme (`DbConnectionFactory`)

İzole `gaziden_test` üzerinde yapılan native bağlantı smoke testinde `DbConnectionFactory.RunSmokeTestAsync` metodunun veritabanı adını `DatabaseConfig.DefaultDatabase` (`"gaziden_db"`) sabitiyle karşılaştırdığı tespit edildi. İlgili kontrol `_config.Database` üzerinden doğrulanacak şekilde güncellendi; rol (`gaziden_app`), `SELECT 1 == 1` ve izolasyon seviyesi (`read committed`) kontrolleri aynen korundu. Debug ve Release derlemeleri `0` hata, `0` uyarı ile tamamlandı.

---

## 5. Doğrulanmış Sonuçlar

### A. Çevrimdışı Kontroller
- **`install_clean_database.ps1` ASCII & Parser kontrolü:** Pure 7-bit ASCII (`0` non-ASCII byte), Windows PowerShell 5.1 AST parser `0` hata.
- **Yanlış veritabanı koruma testleri:** `-TargetDatabase gaziden_db`, `-TargetDatabase gaziden_db -Recreate`, `-TargetDatabase postgres`, `-TargetDatabase production_db` → tümü `ExitCode = 1` ile engellendi.
- **Debug & Release MSBuild:** `0` hata, `0` uyarı.

### B. Canlı PostgreSQL `gaziden_test` ve Manuel WinForms Doğrulaması
- **Temiz kurulum (`install_clean_database.ps1 -TargetDatabase gaziden_test -Recreate -RunSqlTests`):** **PASS** (`28,4 saniye`)
  - Envanter: `11` tablo, `6` view, `9` procedure, `19` trigger, `15` rapor fonksiyonu, `177` seed kaydı.
  - Otomatik SQL testleri: **54/54 PASS** (`phase4_integrity_tests.sql` `28/28`, `phase5_business_rule_tests.sql` `11/11`, `phase5_report_tests.sql` `15/15`).
- **Native bağlantı smoke testi (`test_connection_smoke.ps1`, `gaziden_test` / `gaziden_app`):** **PASS** (`SELECT 1 = 1`, `vw_visible_listings = 14`, `read committed`).
- **Güvenli seed parola atama (`provision_seed_password.ps1`):** **PASS** (PBKDF2-HMAC-SHA256 hash; parola dokümantasyona ve kaynak koda yazılmadı).
- **Manuel WinForms doğrulaması (`gaziden_test`):** Kullanıcı girişi başarıyla doğrulandı.
- **İzolasyon:** Mevcut `gaziden_db` veritabanına ve ortak `gaziden_app` parolasına/yetkilerine dokunulmadı.
