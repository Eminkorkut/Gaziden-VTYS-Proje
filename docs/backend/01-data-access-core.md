# Gaziden — Faz 6.2 Backend Veri Erişim Çekirdeği Dokümantasyonu

## 1. Npgsql Sürüm Seçimi ve NuGet Bağımlılıkları
- **Sabitlenmiş Sürüm:** `Npgsql 8.0.9` (`<PackageReference Include="Npgsql" Version="8.0.9" />`).
- **Gerekçe:** `.NET Framework 4.7.2` yerel olarak `.NET Standard 2.0` destekler. Npgsql `9.0+` `.NET Standard 2.0` desteğini kaldırdığı için `8.0.9`, `.NET Framework 4.7.2` ile uyumlu en güncel ve kararlı 8.0.x bakım sürümüdür.
- **Klasik `.csproj` Uyumu:** `<AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>` korunmuştur; `System.Configuration` referansı eklenmiştir.

## 2. Bağlantı Yapılandırması (`Config/DatabaseConfig.cs` ve `App.config`)
- Öncelikli kaynak: **`GAZIDEN_DB_CONN`** ortam değişkeni.
- `App.config` içerisinde yalnızca gizli olmayan varsayılanlar (`Host=localhost`, `Port=5432`, `Database=gaziden_db`, `ApplicationRole=gaziden_app`, `ConnectionTimeoutSeconds=15`, `CommandTimeoutSeconds=30`) yer alır.
- **Güvenlik Kuralları:** Parola asla sabit kodlanmaz veya loglanmaz (`ToSafeSummary()` parolasız özet üretir). `Username=postgres` varsayılan olarak reddedilir (`allowSuperuserRole = false`); otomatik superuser fallback yoktur.

```powershell
# Oturum bazlı ortam değişkeni örneği (parolayı repository'ye yazmayın)
$env:GAZIDEN_DB_CONN = "Host=localhost;Port=5432;Database=gaziden_db;Username=gaziden_app;Password=<PAROLA>"
```

## 3. `gaziden_app` Minimum Yetkili Rol Kurulumu (`database/setup/01_application_role.sql`)
- `NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS` ile tanımlanır; rol önceden mevcutsa güvenlik bayrakları ve `pg_auth_members` üyelikleri doğrulanır (güvensiz rol tespitinde işlem durdurulur, mevcut parola değiştirilmez).
- `PUBLIC` üzerinden gelen `CONNECT`, `TEMPORARY` (veritabanı), `CREATE` (şema) ve **yalnızca Gaziden nesnelerine ait** `EXECUTE` izinleri açıkça daraltılır (projeyle ilgisiz nesnelere dokunulmaz). Gelecekte eklenecek yeni nesnelerin varsayılan izinleri ayrıca değerlendirilmelidir.
- **PostgreSQL 18 Satır Kilitleme Yetkisi (`FOR SHARE` / `FOR KEY SHARE`):** PostgreSQL 18 dokümantasyonu gereği satır kilitleme en az bir kolonda `UPDATE` yetkisi gerektirir. Bu nedenle `sp_create_listing`/`sp_update_listing` içinde kilitlenen `vehicle_categories` için `UPDATE (is_active)` ve `districts` için `UPDATE (name)` kolon-düzeyi yetkileri verilmiştir (`INSERT`/`DELETE` ve diğer kolonlar kapalıdır; kolon-düzeyi `UPDATE` yetkisinin ilgili kolonda gerçek güncellemeye de izin verdiği bilinerek dokümante edilmiştir). `cities` kilitlenmediği için salt `SELECT` kalır.
- `moderation_history` üzerinde yalnızca `SELECT, INSERT, DELETE` (`UPDATE` yok); 6 View üzerinde salt `SELECT`; 9 Stored Procedure (`OUT` parametreleri hariç gerçek PostgreSQL kimlik imzalarıyla), 4 yardımcı, 15 rapor ve 12 trigger fonksiyonu üzerinde açık `EXECUTE` yetkisi verilir.
- **Güvenlik Sınırı:** Kalın istemci masaüstü uygulaması doğrudan PostgreSQL'e bağlandığından `gaziden_app` rolü son kullanıcı yetkilendirme sınırı değildir; yalnızca şema/DDL/superuser risklerini sınırlar.

## 4. Connection Pooling ve Yaşam Döngüsü (`Data/Postgres/DbConnectionFactory.cs` & `Services/AppServiceContainer.cs`)
- Uygulama yaşam döngüsü boyunca **tek** thread-safe `NpgsqlDataSource` örneği (`AppServiceContainer` sahipliğinde) tutulur.
- `OpenConnectionAsync(CancellationToken)` her işlem için kısa ömürlü havuzlanmış bağlantı açar; çağıran kod `using` ile kapatır.
- `AppServiceContainer.Dispose()` deterministik olarak `ConnectionFactory.Dispose()` (`NpgsqlDataSource.Dispose()`) çağırır.

## 5. Parola Hash Güvenlik Parametreleri (`Security/PasswordHasher.cs`)
- **Algoritma:** PBKDF2-HMAC-SHA256 (`.NET Framework 4.7.2` yerleşik `Rfc2898DeriveBytes(byte[], byte[], int, HashAlgorithmName.SHA256)` — ek kripto NuGet paketi yok).
- **Parametreler:** `600.000` iterasyon (`Min=100.000`, `Max=2.000.000`), `16 byte` kriptografik rastgele salt, `32 byte` hash.
- **Depolama Formatı:** `pbkdf2-sha256$600000$<base64-salt>$<base64-hash>`.
- Sabit zamanlı karşılaştırma (`FixedTimeEquals`), parolaya `Trim`/normalizasyon uygulanmaması, Faz 4 seed placeholder'ının (`!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!`) reddedilmesi ve `NeedsRehash` desteği sağlanmıştır.

## 6. SQLSTATE Hata Sınıflandırması (`Data/Postgres/PostgresErrorTranslator.cs`)
Desteklenen kodlar: `40001` (ConcurrencyConflict — `ShouldAutoRetry=false`), `23505` (UniqueViolation), `23503` (ForeignKeyViolation), `23001` (RestrictViolation), `23514` (CheckViolation), `23502` (NotNullViolation), `42501` (InsufficientPrivilege), `P0001` (BusinessRuleViolation), `40P01` (DeadlockDetected), `57014` (QueryCancelled) + bağlantı hatası (`ConnectionFailure`), zaman aşımı (`Timeout`) ve kullanıcı iptali (`UserCancelled`). Bilinen constraint isimleri Türkçe mesajlara eşlenir; ham SQL/parola/stack trace asla UI'a taşınmaz.

## 7. PostgreSQL Veri Tipi Sözleşmeleri (Faz 6.3–6.5 İçin)
| PostgreSQL Tipi | CLR Tipi | Npgsql / Nullable Kuralı |
|---|---|---|
| `INTEGER` | `int` / `int?` | `NpgsqlDbType.Integer`, `NULL` → `DBNull.Value` |
| `SMALLINT` | `short` / `short?` | `NpgsqlDbType.Smallint` |
| `BIGINT` | `long` / `long?` | `NpgsqlDbType.Bigint` (`COUNT(*)` sonuçları) |
| `NUMERIC(12,2)` | `decimal` / `decimal?` | `NpgsqlDbType.Numeric` |
| `BOOLEAN` | `bool` / `bool?` | `NpgsqlDbType.Boolean` |
| `BYTEA` | `byte[]` | `NpgsqlDbType.Bytea` |
| `BYTEA[]` / `VARCHAR[]` / `SMALLINT[]` | `byte[][]` / `string[]` / `short[]` | `NpgsqlDbType.Array \| NpgsqlDbType.<Tip>` |
| `TIMESTAMPTZ` | `DateTime` (`DateTimeKind.Utc`) | `NpgsqlDbType.TimestampTz`; optimistic concurrency token ham UTC `DateTime` olarak taşınır, asla string'e çevrilmez |

## 8. Testlerin Çalıştırılması ve Native Executable Smoke Test Mimarisi
- **PowerShell Host Riski ve Çözüm:** Windows PowerShell 5.1 host süreci (`powershell.exe`) kendi `powershell.exe.config` yapılandırmasını kullanır; `Gaziden-VTYS-Proje.exe.config` içindeki `.NET Standard 2.0` `<bindingRedirect>` kurallarını (`System.Buffers`, `System.Runtime.CompilerServices.Unsafe`, `System.Text.Json`) yüklemez. Önceki PowerShell tabanlı manuel `AssemblyResolve` / `Assembly.LoadFrom` yaklaşımı gözlemlenen `StackOverflowException` hatası için güçlü bir kök neden adayı olarak değerlendirilmiş ve uygulamanın kendi native `.exe` süreci üzerinden çalıştırılmasıyla gözlemlenen hata giderilmiştir.
- **Native Executable Smoke Test (`--db-smoke-test`):** `Program.Main(string[] args)` yalnızca `--db-smoke-test` argümanı verildiğinde WinForms penceresi açmadan `AppServiceContainer` ve `DbConnectionFactory.RunSmokeTestAsync()` üzerinden 8 aşamalı (`CHECKPOINT 1..8`) salt okunur bağlantı doğrulaması yapar. Normal çalıştırmada WinForms davranışı ve `OutputType=WinExe` tamamen korunur.
- **Exit Code Sözleşmesi:** Tüm doğrulamalar başarılıysa `0` (`SMOKE TEST: PASS`), yapılandırma veya bağlantı hatasında `1` (`SMOKE TEST: FAIL`).
- **Manuel Canlı Bağlantı Smoke Testi:**
  ```powershell
  $env:GAZIDEN_DB_CONN = "Host=localhost;Port=5432;Database=gaziden_db;Username=gaziden_app;Password=<PAROLA>"
  powershell -ExecutionPolicy Bypass -File database\setup\test_connection_smoke.ps1 -Configuration Release
  ```
- **Manuel `gaziden_app` Rol Yetki Testi (gerçek yazma/kilitleme + 42501 engel testleri, `ROLLBACK` ile temizlenir):**
  ```powershell
  psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U gaziden_app -d gaziden_db -f database/tests/phase6_2_role_privilege_tests.sql
  ```
- **Birim Testleri:** `PasswordHasher`, `DatabaseConfig` ve `PostgresErrorTranslator` bağımsız doğrulama komutlarıyla (projeye test framework eklemeden) test edilir.

## 9. Faz 6.2 Doğrulanmış Kapanış Sonuçları (PostgreSQL 18.1)
- **Npgsql 8.0.9 & Derleme:** Debug ve Release build **0 hata, 0 uyarı**.
- **C# Altyapı Birim Testleri:** **34 / 34 PASS** (`PasswordHasher` 600k iterasyon: Hash `1551 ms`, Verify `1521 ms`).
- **PostgreSQL `gaziden_app` Rol ve Yetki Testleri:** `phase6_2_role_privilege_tests.sql` **7 / 7 PASS** (`ROLLBACK` temiz).
- **Native Executable Canlı Smoke Test (`--db-smoke-test`):** **8 / 8 checkpoint PASS**, `StackOverflowException` tekrar oluşmadı (`Database=gaziden_db`, `Current User=gaziden_app`, `PostgreSQL 18.1 x86_64-windows`, `Transaction Isolation=read committed`, `Connection Pooling=True`, `SELECT 1=1`, `vw_visible_listings=14`, `SMOKE TEST: PASS`, `Process Exit Code: 0`).
