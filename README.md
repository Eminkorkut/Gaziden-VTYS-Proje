# Gaziden — İkinci El Taşıt Alım Satım Platformu

**Gazi Üniversitesi Bilgisayar Mühendisliği — BMT-311 Veri Tabanı Yönetim Sistemleri Projesi**

Gaziden; C# Windows Forms ve PostgreSQL 18.1 kullanılarak geliştirilmiş, standart kullanıcı ve yönetici rollerine sahip, ORM kullanmadan parametreli `Npgsql` veri erişim katmanı ve kapsamlı veri tabanı programlaması (View, Stored Procedure, Trigger, Function) üzerine kurulu masaüstü taşıt ilan platformudur.

---

## Teknoloji Yığını

- **Dil & Arayüz:** C# 7.3, Windows Forms, `.NET Framework 4.7.2` (klasik `.csproj`)
- **Veri Tabanı:** PostgreSQL 18.1 (`UTF8`, `READ COMMITTED`)
- **Veri Erişimi:** `Npgsql 8.0.9` (ORM yok, tamamen parametreli asenkron sorgular)
- **Güvenlik:** `PBKDF2-HMAC-SHA256` (600.000 iterasyon), en az yetkili `gaziden_app` uygulama rolü, `GAZIDEN_DB_CONN` ortam değişkeni
- **Roller:** `User` (Standart Kullanıcı) ve `Admin` (Yönetici)

## Veri Tabanı ve Uygulama Özeti

- **Fiziksel Şema (3NF):** `11` tablo (`78` sütun), `11` Primary Key, `12` Foreign Key (`8 RESTRICT`, `4 CASCADE`), `45` CHECK, `3` UNIQUE kısıtı, `17` indeks (`6` Türkçe normalizasyonlu UNIQUE ifade indeksi + `11` performans indeksi), `177` başlangıç (seed) kaydı.
- **Veri Tabanı Programlaması:** `6` View, `9` Stored Procedure (+`3` iş kuralı yardımcı fonksiyonu), `19` Trigger (`12` trigger fonksiyonu), `15` analitik rapor fonksiyonu (+`1` kapsam yardımcısı).
- **Standart Kullanıcı Ekranları:** Giriş/Kayıt (`LoginForm`, `RegisterForm`), Ana Sayfa & Filtreleme (`HomeControl`), İlan Detay & Galeri (`ListingDetailForm`), 5 Adımlı İlan Verme/Düzenleme (`CreateListingForm`, `EditListingForm`), İlanlarım (`MyListingsControl`), Favorilerim (`FavoritesControl`), Profil & Parola (`ProfileControl`).
- **Yönetici Paneli:** Genel Bakış (`AdminDashboardControl`), Kullanıcı Yönetimi (`UserManagementControl`), İlan & Moderasyon Yönetimi (`ListingManagementControl`), Taşıt Kataloğu Yönetimi (`VehicleManagementControl`), 15 Gelişmiş Analitik Rapor ve CSV Dışa Aktarma (`ReportsControl`).

---

## Gereksinimler

- Windows 10/11
- .NET Framework 4.7.2 Developer Pack / Visual Studio (MSBuild)
- PostgreSQL 18.x (`psql` istemci aracı)

---

## Kurulum Adımları

### 1. Veri Tabanı Kurulumu (Sıfırdan)

PostgreSQL üzerinde `gaziden_db` oluşturun ve SQL dosyalarını aşağıdaki bağımlılık sırasıyla çalıştırın:

```powershell
chcp 65001
$env:PGCLIENTENCODING = "UTF8"

psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d postgres -c "CREATE DATABASE gaziden_db WITH ENCODING 'UTF8' TEMPLATE template0;"

psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/01_schema.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/02_constraints.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/03_indexes.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/04_views.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/05_procedures.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/06_triggers.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/07_seed_data.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/08_report_queries.sql
```

### 2. En Az Yetkili Uygulama Rolü (`gaziden_app`)

```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/setup/01_application_role.sql
psql -h localhost -p 5432 -U postgres -d gaziden_db -c "\password gaziden_app"
```

### 3. İzole Temiz Kurulum Doğrulaması (`gaziden_test`)

Mevcut `gaziden_db` veritabanına ve `gaziden_app` parolasına dokunmadan sıfırdan kurulum ve Faz 4/5 SQL testlerini tek komutla doğrulamak için:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\install_clean_database.ps1 -TargetDatabase gaziden_test -Recreate -RunSqlTests
```

Doğrulanmış sonuçlar (`gaziden_test`): `28,4 s` temiz kurulum, **54/54 SQL testi PASS**, `test_connection_smoke.ps1` **PASS** (`DbConnectionFactory` `_config.Database` doğrulamasıyla), `provision_seed_password.ps1` **PASS** ve manuel WinForms kullanıcı girişi **PASS**. Ayrıntılar için: [docs/testing/02-clean-installation.md](docs/testing/02-clean-installation.md)

### 4. Bağlantı Ortam Değişkeni (`GAZIDEN_DB_CONN`)

Parola ve bağlantı bilgileri kaynak koda yazılmaz. Çalıştırmadan önce ortam değişkenini tanımlayın:

```powershell
$env:GAZIDEN_DB_CONN = "Host=localhost;Port=5432;Database=gaziden_db;Username=gaziden_app;Password=<PAROLA>"
```

### 5. Projeyi Derleme

Visual Studio üzerinden veya MSBuild ile derleyin:

```powershell
msbuild Gaziden-VTYS-Proje\Gaziden-VTYS-Proje.csproj /t:Restore,Rebuild /p:Configuration=Release
```

### 6. Seed Hesaplarına Güvenli Parola Atama

Başlangıç (`07_seed_data.sql`) kullanıcıları güvenlik gereği kimlik doğrulamada reddedilen placeholder taşır. Test hesaplarına güvenli PBKDF2 parolası atamak için:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\provision_seed_password.ps1 -Configuration Release
```

Önerilen geliştirme/test hesapları: `kullanici@example.com` (`User`, Aktif), `admin@example.com` (`Admin`, Aktif), `tolga.polat@example.com` (`User`, Pasif).

### 7. Uygulamayı Çalıştırma

```powershell
.\Gaziden-VTYS-Proje\bin\Release\Gaziden-VTYS-Proje.exe
```

---

## Test ve Doğrulama Komutları

- **Bağlantı Smoke Testi (Salt Okunur):**
  ```powershell
  powershell -ExecutionPolicy Bypass -File database\setup\test_connection_smoke.ps1 -Configuration Release
  ```
- **Tam Platform Regresyon Paketi (Standart Kullanıcı 8/8 + Admin 7/7):**
  ```powershell
  powershell -ExecutionPolicy Bypass -File database\setup\test_full_regression.ps1 -Configuration Release -AllowWrite
  ```
- **PostgreSQL Otomatik SQL Testleri (`54/54`):** `database/tests/phase4_integrity_tests.sql`, `phase5_business_rule_tests.sql`, `phase5_report_tests.sql`.

---

## Dokümantasyon

- **Veri Tabanı Tasarımı:** [Kavramsal](docs/database-design/01-conceptual-design.md) · [Mantıksal](docs/database-design/02-logical-design.md) · [ER Diyagramı](docs/database-design/03-er-diagram.md) · [Normalizasyon (3NF)](docs/database-design/04-normalization.md) · [İş Kuralları](docs/database-design/05-business-rules.md) · [Stored Procedure'ler](docs/database-design/06-stored-procedures.md) · [Trigger & Transaction](docs/database-design/07-triggers-and-transactions.md) · [View & 15 Rapor](docs/database-design/08-views-and-report-queries.md)
- **Backend Entegrasyonu:** [Veri Erişim Çekirdeği](docs/backend/01-data-access-core.md) · [Kimlik Doğrulama & Oturum](docs/backend/02-authentication-and-session.md) · [Standart Kullanıcı](docs/backend/03-standard-user-integration.md) · [Yönetici Paneli & Faz 6.6](docs/backend/04-admin-integration.md)
- **Test & Teslim Denetimi:** [Gereksinim Uyumluluğu (Faz 7.1)](docs/testing/01-requirements-compliance.md) · [Temiz Kurulum (Faz 7.2)](docs/testing/02-clean-installation.md) · [Sistem Test Sonuçları (Faz 7.3)](docs/testing/03-system-test-results.md) · [Nihai Teslim Kontrol Listesi (Faz 7.4)](docs/testing/04-delivery-checklist.md) · [Veri Tabanı README](database/README.md)
