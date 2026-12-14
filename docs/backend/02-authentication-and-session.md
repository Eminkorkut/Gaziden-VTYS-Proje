# Gaziden — Faz 6.3: Gerçek Kimlik Doğrulama ve Oturum Yönetimi

Bu belge, Gaziden masaüstü uygulamasında Faz 6.3 kapsamında gerçekleştirilen PostgreSQL tabanlı gerçek kimlik doğrulama, kayıt, parola değişikliği ve merkezi oturum yönetimi altyapısını dokümante eder.

## 1. Kapsam ve Temel İlkeler

- **Veri tabanı kaynağı:** PostgreSQL 18.1 (`gaziden_db`, `users` tablosu, `gaziden_app` en az ayrıcalıklı uygulama rolü).
- **Kriptografik parola koruması:** `PasswordHasher` (PBKDF2-HMAC-SHA256, 16-byte CSPRNG salt, 32-byte hash, 600.000 iterasyon, sabit zamanlı karşılaştırma).
- **Sıfır düz metin parola:** Parolalar hiçbir zaman düz metin olarak saklanmaz, loglanmaz veya komut satırı argümanı olarak geçirilmez.
- **Sıfır hash sızıntısı:** `AuthUserRecord` yalnızca `internal` erişime sahiptir; `PasswordHash` hiçbir zaman UI modellerine, `SessionContext` nesnesine veya kullanıcı listelerine aktarılmaz.
- **DEBUG bypass kaldırma:** `LoginForm` içerisindeki `#if DEBUG` önizleme bağlantıları (`Ana Sayfayı Önizle (DEBUG)` / `Yönetici Panelini Önizle (DEBUG)`) ve `PreviewAppContext` bağımlılığı tamamen kaldırılmıştır.
- **Mock/DB izolasyonu:** Gerçek PostgreSQL oturumu ile Faz 1–3 bellek içi `PreviewAppContext` / `InMemory*Store` yapıları karıştırılmaz. `MainForm` ve `AdminForm` ekranlarının gerçek PostgreSQL depolarına bağlanması Faz 6.4 ve Faz 6.5 kapsamında gerçekleştirilecektir.

## 2. Mimari Bileşenler

| Bileşen | Dosya Yolu | Sorumluluk |
|---|---|---|
| Auth Modelleri | `Gaziden-VTYS-Proje/Models/Auth/AuthModels.cs` | `AuthUserRecord` (`internal`), `LoginResult`, `RegisterRequest`, `RegisterResult`, `ChangePasswordResult`, `UserRoleStatusSnapshot`, `AuthTargetRoute` |
| Oturum Bağlamı | `Gaziden-VTYS-Proje/Models/SessionContext.cs` | Değiştirilemez (immutable) oturum kimliği (`SessionId`), kullanıcı kimliği, ad-soyad, e-posta, rol, kimlik doğrulama zamanı (`AuthenticatedAtUtc`) |
| Oturum Yöneticisi | `Gaziden-VTYS-Proje/Security/SessionManager.cs` | Thread-safe aktif oturum yaşam döngüsü, rol kontrolleri (`IsAuthenticated`, `IsAdmin`), oturum sonlandırma ve `SessionChanged` olayı |
| Auth Repository | `Gaziden-VTYS-Proje/Data/Postgres/AuthRepository.cs` | `users` tablosu üzerinde parametreli async Npgsql sorguları (e-posta okuma, yeni kullanıcı ekleme, güncel rol/durum okuma, atomik parola güncelleme, placeholder-korumalı seed provisioning) |
| Auth Servis Sözleşmesi | `Gaziden-VTYS-Proje/Services/IAuthService.cs` | `LoginAsync`, `RegisterAsync`, `ChangePasswordAsync`, `ValidateCurrentSessionAsync`, `Logout` |
| Auth Servis Implementasyonu | `Gaziden-VTYS-Proje/Services/AuthService.cs` | İş kuralları, giriş doğrulama, zamanlama koruması, pasif hesap engelleme, kayıt, parola değişikliği, oturum doğrulama |
| Servis Konteyneri | `Gaziden-VTYS-Proje/Services/AppServiceContainer.cs` | Tek `DbConnectionFactory` / `NpgsqlDataSource`, `PasswordHasher`, `SessionManager`, `AuthRepository`, `IAuthService` |
| Giriş Noktası | `Gaziden-VTYS-Proje/Program.cs` | `--db-smoke-test`, `--provision-seed-password` ve normal WinForms başlangıcında `AppServiceContainer` yaşam döngüsü |
| Giriş / Kayıt UI | `Gaziden-VTYS-Proje/LoginForm.cs`, `Gaziden-VTYS-Proje/RegisterForm.cs` | Async `IAuthService` çağrıları, çift gönderim engeli, parola alanı temizliği, güvenli oturum geçiş bildirimi |
| Seed Provisioning Aracı | `database/setup/provision_seed_password.ps1` | İnteraktif `Read-Host -AsSecureString` ile seçili Faz 4 seed placeholder hesaplarına güvenli parola atama |

## 3. Kimlik Doğrulama Akışı (`LoginAsync`)

1. E-posta `Trim().ToLowerInvariant()` ile normalize edilir; `UserValidationHelper.IsValidEmail` ve boş parola kontrolü yapılır.
2. `AuthRepository.GetByEmailAsync` parametreli sorgusu çalıştırılır:
   ```sql
   SELECT user_id, first_name, last_name, email, phone, role, status, password_hash
   FROM users
   WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email));
   ```
3. **Zamanlama (Timing) Koruması:**
   - Kullanıcı bulunamazsa veya `password_hash` değeri Faz 4 placeholder'ı (`!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!`) ise, çalışma zamanında üretilen sabit bir dummy PBKDF2 hash'ine karşı `Task.Run(() => _passwordHasher.VerifyPassword(password, dummyHash))` çalıştırılır.
   - Gerçek kullanıcı kaydı varsa yine UI thread'i bloklamamak için `Task.Run(() => _passwordHasher.VerifyPassword(password, user.PasswordHash))` çalıştırılır.
4. **Pasif Hesap Politikası (Account Enumeration Koruması):**
   - Pasif (`Inactive`) hesaplar için parola doğrulaması başarısızsa standart genel hata mesajı (`"E-posta adresi veya şifre hatalı."`) döndürülür; hesabın varlığı veya pasif durumu ifşa edilmez.
   - Yalnızca parola doğrulaması başarılı olduktan sonra `user.Status == UserStatus.Inactive` ise oturum başlatılmadan `"Hesabınız şu anda pasif durumdadır. Giriş yapabilmek için sistem yöneticisi ile iletişime geçin."` mesajı döndürülür.
5. **Başarılı Giriş ve Rol Yönlendirmesi:**
   - `SessionManager.StartAuthenticatedSession(...)` ile yeni `SessionId` üreten değiştirilemez `SessionContext` başlatılır.
   - `UserRole.Admin` için `AuthTargetRoute.AdminWorkspace`, `UserRole.User` için `AuthTargetRoute.UserWorkspace` belirlenir.
   - Faz 6.3 sınırları gereği `LoginForm`, doğrulanan kullanıcı/rol/hedef ekran bilgisini gösterir ve onay sonrasında aktif oturumu `Logout()` ile güvenli biçimde sonlandırır (Mock ekranlar açılmaz).

## 4. Kullanıcı Kayıt Akışı (`RegisterAsync`)

1. Ad, soyad, e-posta, Türkiye telefon numarası, parola politikası ve parola onayı `UserValidationHelper` üzerinden doğrulanır (UI + servis katmanında çift doğrulama).
2. `PasswordHasher.HashPassword` işlemi `Task.Run` ile arka plan iş parçacığında hesaplanır.
3. `AuthRepository.CreateStandardUserAsync` sabit olarak `role = 'User'` ve `status = 'Active'` değerleriyle `INSERT INTO users (...) VALUES (...) RETURNING user_id;` çalıştırır.
   - Kayıt ekranından `Admin` rolü veya farklı hesap durumu seçilemez; SQL seviyesinde sabitlenmiştir.
4. Benzersizlik ihlali (`23505`, `uq_users_email_normalized`) `PostgresErrorTranslator` üzerinden güvenli Türkçe mesaja (`"Bu e-posta adresi ile kayıtlı bir hesap zaten mevcut."`) dönüştürülür.

## 5. Parola Değişikliği ve Atomik Güncelleme (`ChangePasswordAsync`)

- Mevcut oturum `SessionManager` üzerinden zorunlu olarak doğrulanır.
- Yeni parola `UserValidationHelper.ValidatePassword` ile kontrol edilir ve mevcut parolayla aynı olmaması doğrulanır.
- Veri tabanından güncel `status` ve `password_hash` okunur; pasif hesaplarda ve mevcut parola eşleşmediğinde işlem reddedilir.
- `AuthRepository.UpdatePasswordHashAtomicAsync` şu atomik koşulla güncelleme yapar:
  ```sql
  UPDATE users
  SET password_hash = @new_password_hash
  WHERE user_id = @user_id
    AND status = 'Active'
    AND password_hash = @expected_current_hash;
  ```
- Eşzamanlı başka bir güncelleme veya hesap pasifleştirme gerçekleştiyse `affectedRows == 0` döner ve işlem güvenli biçimde reddedilir.

## 6. Oturum Doğrulama ve Yaşam Döngüsü (`SessionManager` & `ValidateCurrentSessionAsync`)

- `SessionContext` değiştirilemez (immutable) yapıdadır; `PasswordHash` alanı içermez.
- `SessionManager` kilit nesnesi (`lock`) ile thread-safe erişim sağlar ve `SessionChanged` olayını tetikler.
- `Logout()` aktif oturumu anında `null` yapar; eski `SessionId` geçersiz hale gelir.
- `ValidateCurrentSessionAsync()` veri tabanından kullanıcının güncel `role` ve `status` bilgisini okur:
  - Kullanıcı silinmişse veya `Inactive` durumuna geçmişse oturumu sonlandırır ve `false` döner.
  - Rol değişmişse güncel rolle yeni bir `SessionContext` yeniler.
- `AppServiceContainer.Dispose()` çağrıldığında önce `SessionManager.EndSession()`, ardından `ConnectionFactory.Dispose()` yürütülür.

## 7. Seed Hesaplarının Parola Hazırlama Politikası ve UTF-8 BOM Düzeltmesi

Faz 4 sentetik başlangıç verileri `users.password_hash` sütununda bilerek girişe kapalı `!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!` değerini taşır.

- Otomatik toplu parola ataması yapılmaz ve repository içinde sabit geliştirme parolası tutulmaz.
- Yalnızca kullanıcının açıkça seçtiği test hesapları için interaktif araç sunulur:
  ```powershell
  powershell -ExecutionPolicy Bypass -File database\setup\provision_seed_password.ps1 -Configuration Release
  ```
- Salt okunur tanılama (diagnostic) modu hiçbir `UPDATE` çalıştırmadan ve parola istemeden stdin/PostgreSQL eşleşmesini doğrular:
  ```powershell
  powershell -ExecutionPolicy Bypass -File database\setup\provision_seed_password.ps1 -Configuration Release -Diagnostic
  ```
- Script parolayı `Read-Host -AsSecureString` ile okur ve komut satırı argümanı kullanmadan `Gaziden-VTYS-Proje.exe --provision-seed-password` sürecinin `stdin` akışına BOM-suz UTF-8 baytları olarak iletir.
- `AuthRepository.ProvisionSeedPasswordAsync` yalnızca `WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email)) AND password_hash = '!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!'` koşulunu sağlayan satırı günceller; gerçek kullanıcı parolalarına dokunmaz.

### UTF-8 BOM Kalıcılık Hatası Kök Nedeni ve Kalıcı Çözüm
- **Kök neden:** `.NET Framework 4.7.2` çalışma zamanında `Process.Start()` (`RedirectStandardInput = true`) yürütülürken `Process`, mevcut `Console.InputEncoding` ile bir `StreamWriter` oluşturur ve `AutoFlush = true` atamasında `encoding.GetPreamble()` (UTF-8 host ortamında 3 baytlık `0xEF 0xBB 0xBF` BOM) değerini daha script `BaseStream.Write` çağırmadan pipe'a yazar. Ayrıca `WinExe` alt sürecinde `Console.In` varsayılan olarak `windows-1254` ile okuduğunda bu 3 bayt `ï»¿` karakterlerine dönüşerek `LOWER(BTRIM(@email))` eşleşmesini bozmuştur.
- **Kalıcı çözüm:**
  1. `database/setup/provision_seed_password.ps1`, `$process.Start()` öncesinde `[Console]::InputEncoding` değerini `UTF8Encoding($false, $true)` olarak ayarlar, `$process.StandardInput.Encoding.GetPreamble().Length -eq 0` kontrolünü yapar, ham BOM-suz UTF-8 baytlarını doğrudan `BaseStream` üzerinden yazar ve `finally` bloğunda önceki `[Console]::InputEncoding` değerini geri yükler. Script dosyası Windows PowerShell 5.1 Türkçe metin uyumluluğu için UTF-8 BOM ile kaydedilmiştir (alt süreç stdin aktarımını etkilemez).
  2. `Program.cs` yalnızca CLI modlarında (`--db-smoke-test`, `--provision-seed-password`) `StrictUtf8NoBom = new UTF8Encoding(false, true)` ile stdin/stdout/stderr akışlarını açıkça yapılandırır ve geçersiz UTF-8 baytlarında `DecoderFallbackException` üretir.
  3. `UserValidationHelper.IsValidEmail` e-posta içinde `U+FEFF`, `U+200B`, `UnicodeCategory.Format`, `UnicodeCategory.Control` ve geçersiz görünmez Unicode kategorilerini reddeder; parolaya ise hiçbir `Trim` veya normalizasyon uygulanmaz.

Önerilen manuel test hesapları (her biri için farklı parola belirleyin):
1. Aktif standart kullanıcı: `kullanici@example.com` (`user_id = 1`, `User`, `Active`)
2. Aktif yönetici: `admin@example.com` (`user_id = 100`, `Admin`, `Active`)
3. Pasif standart kullanıcı: `tolga.polat@example.com` (`user_id = 21`, `User`, `Inactive`)

## 8. Doğrulama Sonuçları ve Kapsam Sınırları

### A. Canlı PostgreSQL 18.1 ve WinForms Doğrulamaları (Kullanıcı Tarafından Tamamlandı)
- Npgsql bağlantı smoke testi regresyonu: **PASS**
- UTF-8 BOM probleminin canlı diagnostic ve provisioning ortamında giderilmesi: **PASS**
- `user_id = 1`, `21` ve `100` seed hesaplarına güvenli parola atanması: **PASS**
- PostgreSQL `users.password_hash` sütununda `pbkdf2-sha256$600000$...` hash formatı doğrulaması: **PASS**
- Standart kullanıcı (`User`) girişi: **PASS**
- Yönetici (`Admin`) girişi: **PASS**
- Pasif (`Inactive`) kullanıcı girişinin engellenmesi: **PASS**
- Yanlış parola reddi: **PASS**
- Var olmayan kullanıcı reddi: **PASS**
- Placeholder parolalı hesapla giriş reddi: **PASS**
- `RegisterForm` üzerinden yeni kullanıcı kaydı (`role = 'User'`, `status = 'Active'`): **PASS**
- Mükerrer e-posta kaydının reddedilmesi: **PASS**
- Yeni oluşturulan kullanıcı hesabıyla başarılı giriş: **PASS**

### B. Derleme ve Çevrimdışı Otomatik Testler
- **MSBuild Debug ve Release Rebuild:** `0` hata, `0` uyarı.
- **Gerçek Launcher ve Hat Düzeyi BOM Testleri (`provision_seed_password.ps1` + `WinExe`):** `5/5 PASS` (`UTF8(BOM=true)`, `UTF8(BOM=false)`, `Windows-1254`, `IBM857`, ilk 3 bayt doğrulaması).
- **Encoding, Unicode/Türkçe Parola ve Süreç Sınırı Testleri:** `11/11 PASS`.
- **Faz 6.3 Birim ve CLI Regresyon Testleri:** `11/11 PASS`.

### C. Canlı Ortamda Henüz Doğrulanmamış / Sonraki Fazlara Bırakılan Senaryolar
- **Atomik parola değişikliği (`AuthService.ChangePasswordAsync` / `AuthRepository.UpdatePasswordHashAtomicAsync`):** Altyapı implemente edilmiş ve derlenmiş olup, `ProfileControl` UI entegrasyonu ve canlı PostgreSQL eşzamanlılık doğrulaması **Faz 6.4** kapsamında gerçekleştirilecektir (canlı ortamda henüz test edilmemiştir).
- **Oturum yenileme/doğrulama (`AuthService.ValidateCurrentSessionAsync`):** Altyapı implemente edilmiş olup, aktif çalışma ekranları içindeki canlı rol/pasifleştirme denetimi **Faz 6.4 / Faz 6.5** kapsamında test edilecektir.
- **`Logout()`:** `SessionManager` birim testlerinde ve `LoginForm` oturum doğrulama penceresi kapanışında doğrulanmıştır; tam `MainForm` / `AdminForm` çıkış döngüsü **Faz 6.4 / Faz 6.5** ile tamamlanacaktır.
- **`MainForm` ve `AdminForm` PostgreSQL entegrasyonu:** Gerçek oturum ile bellek içi önizleme depolarını karıştırmamak için bilinçli olarak **Faz 6.4** (kullanıcı ekranları) ve **Faz 6.5** (yönetici ekranları) kapsamına bırakılmıştır.
