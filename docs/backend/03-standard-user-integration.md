# Gaziden — Faz 6.4: Standart Kullanıcı PostgreSQL Backend Entegrasyonu

Bu belge, Gaziden masaüstü uygulamasında standart kullanıcı ekranlarının PostgreSQL 18.1 backend katmanına aşamalı entegrasyonunu dokümante eder.

---

## Faz 6.4.2 — Katalog Repository ve Servis Katmanı

### 1. Mimari Bileşenler

| Bileşen | Dosya Yolu | Sorumluluk |
|---|---|---|
| Katalog Modelleri | `Gaziden-VTYS-Proje/Models/CatalogReferenceModels.cs` | `VehicleCategoryModel`, `CityModel` (`PlateCode` `string`), `DistrictModel` |
| Mevcut Marka/Model Modelleri | `Gaziden-VTYS-Proje/Models/VehicleBrandModel.cs`, `VehicleModelEntry.cs` | Değiştirilmeden yeniden kullanılır (Admin Mock ekranlarıyla tam uyumlu) |
| Katalog Repository | `Gaziden-VTYS-Proje/Data/Postgres/CatalogRepository.cs` | `public.brands`, `public.vehicle_models`, `public.vehicle_categories`, `public.cities`, `public.districts` ve `public.vw_visible_listings` üzerinde salt okunur parametreli async Npgsql sorguları |
| Katalog Servisi | `Gaziden-VTYS-Proje/Services/CatalogService.cs` | Parametre doğrulama, `SessionManager` oturum kontrolü, `CancellationToken` propagasyonu ve `PostgresErrorTranslator` hata çevirisi |
| Servis Konteyneri | `Gaziden-VTYS-Proje/Services/AppServiceContainer.cs` | Tek `DbConnectionFactory` (`NpgsqlDataSource`) üzerinden `CatalogRepository` ve `CatalogService` paylaşımı |

### 2. Aktif ve Pasif Katalog Politikası

- **Yeni ilan oluşturma (`CreateListingForm`, Faz 6.4.4):**
  - `GetActiveBrandsAsync(requireActiveModel: true)` yalnızca `brands.is_active = TRUE` ve en az bir aktif modele sahip markaları döndürür.
  - `GetActiveModelsAsync(brandId)` hem markanın (`b.is_active = TRUE`) hem modelin (`vm.is_active = TRUE`) aktif olmasını zorunlu kılar.
  - `GetActiveCategoriesAsync()` yalnızca `vehicle_categories.is_active = TRUE` kategorilerini döndürür.
- **Mevcut ilan düzenleme (`EditListingForm`, Faz 6.4.4):**
  - Mevcut ilanın bağlı olduğu marka, model veya kategori sonradan pasifleştirilmiş olabilir (`sp_update_listing` mevcut pasif seçimin korunmasına izin verir, yeni seçim olarak pasif kaydı reddeder).
  - `GetBrandByIdAsync`, `GetModelByIdAsync` ve `GetCategoryByIdAsync` aktiflik durumundan bağımsız tekil kayıt döndürerek (`IsActive` korunur) mevcut pasif seçimin UI'da korunmasını sağlar.
- **Ana sayfa filtre katalogları (`HomeControl`, Faz 6.4.3):**
  - `GetFilterBrandsAsync()` ve `GetFilterModelsAsync(brandId)` yalnızca `public.vw_visible_listings` içinde karşılığı bulunan benzersiz kayıtları (`EXISTS`) döndürür.
  - Pasif bir marka/modele bağlı mevcut görünür ilan varsa filtre listesinde yer alır; görünür ilanı olmayan marka/modeller gösterilmez.

### 3. `CatalogService` Oturum Doğrulama Yaklaşımı

- Bir ekran yüklenirken birden fazla salt okunur katalog sorgusu (marka, model, kategori, şehir, ilçe) arka arkaya çalıştırılır.
- Her dropdown sorgusu öncesinde `IAuthService.ValidateCurrentSessionAsync()` çağrısı yapmak gereksiz tekrarlı `SELECT role, status FROM users` yükü oluşturacağından, `CatalogService` her metotta bellek içi `SessionManager.RequireAuthenticatedSession()` kontrolünü yürütür; canlı veri tabanı oturum doğrulaması (`ValidateCurrentSessionAsync`) ekran açılışı ve yazma işlemleri sınırında yapılır.
- Katalog sorgularında `userId` parametresi taşınmaz ve hiçbir yazma işlemi yapılmaz.

### 4. Npgsql Tip Eşleştirmeleri ve Asenkron Standartlar

- `INTEGER` ↔ `int` (`NpgsqlDbType.Integer`)
- `VARCHAR(100)` ↔ `string`
- `CHAR(2)` (`cities.plate_code`) ↔ `string` (baştaki sıfırlar korunur, ör. `"06"`)
- `BOOLEAN` ↔ `bool`
- `TIMESTAMPTZ` ↔ `DateTime` (`reader.GetFieldValue<DateTimeOffset>(i).UtcDateTime`, nullable `updated_at` için `IsDBNull`)
- Tüm repository metotları `OpenConnectionAsync`, `ExecuteReaderAsync`, `ReadAsync`, `CancellationToken` ve `ConfigureAwait(false)` kullanır; I/O işlemleri `Task.Run` içine sarılmaz; cache kullanılmaz (PostgreSQL tek doğruluk kaynağıdır).

### 5. Native Katalog Smoke Test Mekanizması

Salt okunur `CatalogRepository` doğrulaması için sahte oturum oluşturmadan doğrudan `Gaziden-VTYS-Proje.exe --catalog-smoke-test` çalıştırılır:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_catalog_smoke.ps1 -Configuration Release
```

### 6. Doğrulama Durumu (Faz 6.4.2)

- **Tamamlanan çevrimdışı doğrulamalar:** Debug ve Release MSBuild (`0` hata, `0` uyarı), `CatalogRepository` / `CatalogService` null-guard, geçersiz ID, `PlateCode`, `CancellationToken`, oturum reddi, tek `DbConnectionFactory`, `--catalog-smoke-test` boş ortam değişkeni reddi, Faz 6.3 çevrimdışı regresyonları (`27/27 PASS`).
- **Kullanıcı tarafından çalıştırılacak canlı doğrulamalar:** `test_catalog_smoke.ps1 -Configuration Release` ve `test_connection_smoke.ps1 -Configuration Release` (canlı `gaziden_db` üzerinde henüz çalıştırılmamıştır).


---

## Faz 6.4.3 — MainForm, Ana Sayfa ve İlan Detayları PostgreSQL Entegrasyonu

### 1. Yeni ve Güncellenen Bileşenler

| Bileşen | Dosya Yolu | Sorumluluk |
|---|---|---|
| Filtre / Sıralama Modeli | `Gaziden-VTYS-Proje/Models/ListingFilterCriteria.cs` | `ListingSortOption` (7 sıralama seçeneği) ve `ListingFilterCriteria` + `Validate()` |
| Görsel Modeli ve Decoder | `Gaziden-VTYS-Proje/Models/ListingBinaryImage.cs` | `ListingBinaryImage` ve `ListingImageDecoder.DecodeToOwnedBitmap` (`MemoryStream`'den bağımsız güvenli `Bitmap`, bozuk veride `null`) |
| İlan Okuma Repository | `Gaziden-VTYS-Proje/Data/Postgres/ListingRepository.cs` | `vw_visible_listings`, `vw_listing_details` (`is_publicly_visible = TRUE`) ve `listing_images` (toplu 50'lik parçalarla `display_order = 1` kapak + galeri) salt okunur sorguları |
| Favori Okuma Repository | `Gaziden-VTYS-Proje/Data/Postgres/FavoriteRepository.cs` | `GetFavoriteListingIdsAsync` (`ANY(@listing_ids)`) ve `IsFavoriteAsync` (yalnızca `SELECT`; yazma Faz 6.4.5'te) |
| İlan Servisi | `Gaziden-VTYS-Proje/Services/ListingService.cs` | `GetHomeListingsAsync` ve `GetListingDetailAsync`; canlı `ValidateCurrentSessionAsync`, toplu favori/kapak yükleme, tek arka plan `Task.Run` ile sıralı görsel decode, kısmi görsel hatası ayrımı |
| Ekran Entegrasyonları | `LoginForm.cs`, `MainForm.cs`, `HomeControl.cs`, `ListingDetailForm.cs` | Gerçek `User` oturumu → `MainForm(AppServiceContainer)` → gerçek PostgreSQL `HomeControl` & `ListingDetailForm`; `Admin` oturumu Faz 6.5'e kadar geçici bildirimde kalır |

### 2. Görünürlük, Arama, Filtreleme ve Sıralama Politikası

- **Görünürlük:** `public.vw_visible_listings` tek doğruluk kaynağıdır (`Active` + `Unrestricted` + aktif satıcı). Detay sorgusu `public.vw_listing_details WHERE listing_id = @id AND is_publicly_visible = TRUE` koşulunu uygular; görünür olmayan ilanların satıcı telefonu, açıklaması veya galerisi UI'ya taşınmaz.
- **Arama:** `%`, `_`, `\` karakterleri `EscapeLikePattern` ile kaçırılır; PostgreSQL tarafında `LOWER(TRANSLATE(col, 'Iİ', 'ıi')) LIKE LOWER(TRANSLATE(@search_pattern, 'Iİ', 'ıi')) ESCAPE '\'` ile `tr-TR` uyumlu arama yapılır.
- **Sıralama:** Yalnızca `ListingRepository.ResolveOrderByClause` beyaz listesindeki sabit `ORDER BY` ifadeleri kullanılır; eşitlik durumunda `vl.listing_id DESC` deterministik ikinci sıralaması uygulanır.

### 3. Görsel Sahipliği ve N+1 Önleme

- Liste sorgusu `BYTEA` çekmez; ardından en fazla 50'şerlik parçalar halinde `listing_images INNER JOIN vw_visible_listings WHERE display_order = 1` ile yalnızca kapak görselleri tek/parçalı sorguda alınır.
- PostgreSQL modunda `HomeControl` kendi `_ownedCardImages` listesini, `ListingDetailForm` ise `_ownsGalleryImages = true` ile kendi galeri `Bitmap` nesnelerini sahiplenir ve yeniden çizimde/kapanışta `Dispose` eder. Mock modunda görsel sahipliği store'da kalmaya devam eder.

### 4. Oturum Güvenliği, Logout ve Mock/Admin Uyumluluğu

- Her `GetHomeListingsAsync` ve `GetListingDetailAsync` çağrısında `IAuthService.ValidateCurrentSessionAsync()` ile canlı hesap durumu doğrulanır; ayrıca işlem başında yakalanan `SessionId` sonuç UI'ya yazılmadan önce tekrar kontrol edilir.
- `MainForm` Çıkış Yap butonuyla `ClosedByLogout = true`, aktif sorgu iptali, `AuthService.Logout()` ve `LoginForm`'a dönüş sağlar; pencere `X` kapanışı uygulamayı temiz biçimde sonlandırır (`AppServiceContainer` yalnızca uygulama kapanışında `Dispose` edilir).
- `MyListingsControl`, `FavoritesControl`, `ProfileControl` ve `CreateListingForm` gerçek kullanıcıya Mock veri göstermez; Faz 6.4.4/6.4.5/6.4.6 geçiş bildirimi verir.
- `ListingDetailForm`'un mevcut 5 Mock constructor'ı Admin `ListingManagementControl` uyumluluğu için korunmuştur.
- Not: Ortak `gaziden_app` rolü kullanıcı bazlı PostgreSQL güvenlik sınırı (RLS) sağlamaz; kullanıcı izolasyonu `SessionManager` + `AuthService` + SQL görünürlük/sahiplik koşullarıyla sağlanır.

### 5. Native İlan Okuma Smoke Test Komutu

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_listing_read_smoke.ps1 -Configuration Release
```

### 6. Doğrulama Sonuçları (Faz 6.4.3)

#### A. Doğrulanmış Native ve Otomatik Test Sonuçları
- **`test_listing_read_smoke.ps1 -Configuration Release`:** **PASS** (`Process Exit Code: 0`)
  - `Database / Role`: `gaziden_db / gaziden_app`
  - `Visible Listings`: `14 / 14` (`vw_visible_listings` ile birebir uyumlu)
  - `Hidden Listing Guard`: **PASS** (`listing_id = 1011 -> null`)
  - `Filters / Search / Sort`: **PASS**
  - `Cover Batch / Image Decode`: `14 / 14` okuma, `14 / 14` decode
  - `Detail & Gallery`: **PASS**
  - `Favorites ReadOnly`: **PASS** (`BatchCount = 3`)
  - `MissingId & Cancel`: **PASS**
  - `Resource Disposal`: **Completed**
- **`test_catalog_smoke.ps1 -Configuration Release`:** **PASS**
- **`test_connection_smoke.ps1 -Configuration Release`:** **8/8 checkpoint PASS**
- **Çevrimdışı testler:** **48/48 PASS** (`10/10` Faz 6.4.3 + `11/11` Faz 6.4.2 + `27/27` Faz 6.3).
- **Debug ve Release MSBuild:** `0` hata, `0` uyarı.

#### B. Kullanıcı Tarafından Onaylanan Manuel WinForms Testleri
Aşağıdaki senaryolar kullanıcı tarafından canlı WinForms uygulamasında doğrulanmış ve onaylanmıştır:
- Gerçek standart kullanıcı girişi, gerçek `MainForm` erişimi ve kullanıcı adı/oturum bilgilerinin görüntülenmesi.
- PostgreSQL ilanlarının listelenmesi, arama, filtreleme, sıralama ve hızlı filtre değişikliklerinde asenkron yönetim.
- İlan detayları, fotoğraf galerisi, satıcı bilgileri ve telefon gösterme/gizleme.
- Favori durumunun okunması ve favori yazma işlemlerinin engellenmesi.
- Henüz entegre edilmemiş Mock ekranların (`MyListings`, `Favorites`, `Profile`, `İlan Ver`) erişim kontrolü.
- `Logout`, ikinci kullanıcıyla giriş ve kullanıcı oturumları arasında veri izolasyonu.
- Aktif hesabın pasifleştirilmesi sonrası oturumun sonlandırılması ve `session.test@example.com` geçici test hesabının temizlenmesi *(Not: Hesap pasifleştirme ve geçici hesap temizliği için bağımsız SQL çıktısı paylaşılmamış olup kullanıcı onaylı manuel test sonucu olarak kaydedilmiştir).*
- Yönetici (`Admin`) hesabının Mock `AdminForm`'a yönlendirilmemesi.

#### C. Sonraki Fazlara Bırakılan Kapsam ve Kontrollü Testler
- Görünür olmayan kendi ilanlarına erişim politikası: **Faz 6.4.4** kapsamında genişletilecektir.
- Pasif katalog senaryosu, uzun süreli bellek tüketimi, GDI+ kaynak yönetimi ve aktif oturum sırasında rol değişikliği testleri: **Faz 6.4.7** kontrollü test kapsamına alınmıştır.


---

## Faz 6.4.4 — PostgreSQL İlan CRUD ve Görsel Yönetimi Entegrasyonu

### 1. Yeni ve Genişletilen Bileşenler
- **Yeni model dosyası:** `Models/ListingWriteModels.cs` (`CreateListingDbCommand`, `UpdateListingDbCommand`, `CreateListingDbResult`, `ListingMutationResult`, `MyListingsReadResult`, `ListingForEditReadResult`, `ListingImageValidator`).
- **Genişletilen modeller:** `Models/ListingDraftModel.cs` (`CategoryId`, `CityId`, `DistrictId`, `ExistingImageId`, `RawBytes`, `MimeType`, `OwnsDisplayImage`).
- **Genişletilen repository (`Data/Postgres/ListingRepository.cs`):**
  - Sahip bazlı okuma (`owner_id = @owner_id`): `GetOwnerListingsAsync`, `GetOwnerCoverImagesByListingIdsAsync`, `GetOwnerListingDetailByIdAsync`, `GetOwnerGalleryImagesByListingIdAsync`.
  - 4 Stored Procedure yazma metodu (`CommandType.Text`, açık `CALL`, açık `NpgsqlTransaction` `CommitAsync`/`RollbackAsync`): `CreateListingAsync` (`sp_create_listing`), `UpdateListingAsync` (`sp_update_listing`), `DeleteListingAsync` (`sp_delete_listing`), `ChangeListingStatusAsync` (`sp_change_listing_status`).
- **Genişletilen servis (`Services/ListingService.cs`):** `GetMyListingsAsync`, `GetMyListingDetailAsync`, `GetMyListingForEditAsync`, `CreateListingAsync`, `UpdateListingAsync`, `ChangeListingStatusAsync`, `DeleteListingAsync` — tümü `User` rolü ve canlı `ValidateCurrentSessionAsync()` zorunluluğu taşır.
- **Ekran entegrasyonları:** `CreateListingForm.cs`, `EditListingForm.cs`, `MyListingsControl.cs`, `ListingDetailForm.cs` (`ownerAccess`), `MainForm.cs` (`İlanlarım` ve `İlan Ver` etkinleştirildi; `Favorilerim` ve `Profilim` Faz 6.4.5/6.4.6'ya bırakıldı).

### 2. Transaction, Optimistic Concurrency ve Fotoğraf Yönetimi
- Her yazma metodu kendi `NpgsqlTransaction(IsolationLevel.ReadCommitted)` sınırı içinde çalışır; ertelenmiş constraint trigger'lar (`trg_listing_images_integrity`, `trg_vehicle_require_listing`) `CommitAsync` sırasında denetlenir, hata halinde `RollbackAsync` çalışır. `40001` ve `40P01` hatalarında otomatik retry yapılmaz; ağ/iptal durumunda belirsiz commit uyarısı (`IsCommitOutcomeUncertain`) verilir.
- `EditListingForm` orijinal `ConcurrencyUpdatedAt` (`DateTimeOffset?`) değerini tam hassasiyetle saklar; `p_check_concurrency = TRUE` ile gönderir; `SQLSTATE 40001` çakışmasında kullanıcının verisini silmeden yeniden yükleme seçeneği sunar.
- Fotoğraflar `ListingImageValidator` ile boyut (`<= 10 MiB`), piksel üst sınırı (`<= 12000`), JPEG/PNG binary signature (`FF D8 FF` / `89 50 4E 47 0D 0A 1A 0A`) ve kapak sırası (`display_order = 1`) bakımından doğrulanır. Düzenlemede fotoğraf imzası değişmediyse `p_replace_images = FALSE` gönderilerek mevcut `BYTEA` verileri yeniden yazılmaz.
- Pasif katalog referansları `EditListingForm` açılışında `CatalogService.GetCategoryByIdAsync` / `GetBrandByIdAsync` / `GetModelByIdAsync` ile korunur (`(Pasif - Mevcut)`), yeni seçim olarak yalnızca aktif kataloglar sunulur.

### 3. Kontrollü Native İlan CRUD Smoke Test Komutu (Opt-In)

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_listing_write_smoke.ps1 -Configuration Release -AllowWrite
```

*(Varsayılan olarak `-AllowWrite` olmadan çalışmaz; Bölüm A tek transaction ROLLBACK, Bölüm B ise tek geçici ilanla COMMIT + `finally` içinde garantili `sp_delete_listing` temizliği yapar. Mevcut seed kayıtlarına dokunmaz; PostgreSQL identity sequence değerlerinin rollback/delete ile geri sarılmadığı unutulmamalıdır.)*

### 4. Doğrulama Sonuçları (Faz 6.4.4)

#### A. Doğrulanmış Native ve Otomatik Test Sonuçları
- **`test_listing_write_smoke.ps1 -Configuration Release -AllowWrite`:** **PASS** (`Process Exit Code: 0`)
  - `Phase A Rollback TX`: **PASS**
  - `Phase B Create Commit`: **PASS**
  - `Update & SQLSTATE 40001`: **PASS**
  - `Auth & Owner 42501`: **PASS**
  - `Delete Cleanup`: **PASS** (`listing_id = 1073`)
  - `Resource Disposal`: **Completed**
- **Çevrimdışı testler:** **56/56 PASS** (`8/8` Faz 6.4.4 + `10/10` Faz 6.4.3 + `11/11` Faz 6.4.2 + `27/27` Faz 6.3).
- **Debug ve Release MSBuild:** `0` hata, `0` uyarı.

#### B. Kullanıcı Tarafından Onaylanan Manuel WinForms Testleri
Aşağıdaki senaryolar kullanıcı tarafından canlı WinForms uygulamasında doğrulanmış ve onaylanmıştır:
- Yeni ilan oluşturma (`CreateListingForm` -> `sp_create_listing`).
- Mevcut ilanı düzenleme (`EditListingForm` -> `sp_update_listing`).
- İlan fotoğrafı değiştirme ve kaydetme.
- İlan durum yönetimi: pasifleştirme (`Active -> Inactive`), yeniden aktifleştirme (`Inactive -> Active`) ve satıldı durumuna geçirme (`Active / Inactive -> Sold`).
- İlan silme (`sp_delete_listing`).

#### C. Sonraki Fazlara Bırakılan Kapsam ve Kontrollü Testler
- `Favorilerim` yazma/listeleme entegrasyonu: **Faz 6.4.5** kapsamında gerçekleştirilecektir.
- `Profilim` ve parola değiştirme ekranı entegrasyonu: **Faz 6.4.6** kapsamında gerçekleştirilecektir.
- Kapsamlı regresyon testleri ve pasif katalog senaryosu testleri (ek olarak uzun süreli bellek/GDI+ ve aktif oturum rol değişikliği): **Faz 6.4.7** kontrollü test kapsamına bırakılmıştır.

---

## Faz 6.4.5 — PostgreSQL Favori Yönetimi Entegrasyonu

### 1. Repository ve Service Sözleşmeleri
- **Yeni model dosyası:** `Models/FavoriteOperationModels.cs` (`FavoriteDisplayCategory`, `FavoriteAddOutcome`, `FavoriteRemoveOutcome`, `FavoriteDisplayClassifier`, `FavoriteListingItemModel`, `MyFavoritesReadResult`, `FavoriteMutationResult`, `FavoriteWriteDbResult`).
- **Genişletilen repository (`Data/Postgres/FavoriteRepository.cs`):**
  - Mevcut salt okunur metotlar korundu: `GetFavoriteListingIdsAsync`, `IsFavoriteAsync`.
  - Yeni metotlar: `GetUserFavoriteListingsAsync` (yalnızca özet kart sütunları; açıklama/telefon/moderasyon notu/BYTEA yok), `GetFavoriteCoverImagesByListingIdsAsync` (`favorites` + `vw_visible_listings` erişim kontrollü toplu kapak okuma), `AddFavoriteAsync` (`INSERT ... SELECT FROM users JOIN vw_visible_listings ON CONFLICT DO NOTHING RETURNING`), `RemoveFavoriteAsync` (`DELETE ... WHERE user_id = @user_id AND listing_id = @listing_id RETURNING`).
- **Yeni servis (`Services/FavoriteService.cs`):**
  - `GetMyFavoritesAsync`, `AddFavoriteAsync`, `RemoveFavoriteAsync`, `SetFavoriteAsync` (açık ekleme/kaldırma niyetiyle idempotent), `ToggleFavoriteAsync`.
  - Kullanıcı kimliği yalnızca doğrulanmış `SessionContext.UserId` üzerinden alınır; her korumalı işlemde `User` rolü ve canlı `ValidateCurrentSessionAsync()` denetlenir.
  - Belirsiz commit durumunda körlemesine tekrar toggle yapılmaz; PostgreSQL'den güncel durum yeniden okunur.
  - `AppServiceContainer.FavoriteService` olarak merkezi kapsayıcıya bağlandı.

### 2. Favori Görünürlük Politikası, Mükerrer Kayıt Koruması ve Kullanıcı İzolasyonu
- **Görünürlük sınıflandırması (`FavoriteDisplayClassifier`):**
  - Görünür ilan (`Active + Unrestricted + aktif satıcı`): `Aktif` (`CanOpenDetail = true`, kapak fotoğrafı görünür).
  - Satılmış ilan (`Sold`): `Satıldı` (`CanOpenDetail = false`, detay açma engelli, kapak görseli çekilmez).
  - `Inactive`, `Restricted` veya pasif satıcı nedeniyle görünmeyen ilan: `Yayında Değil` (`CanOpenDetail = false`, detay açma engelli, kapak görseli çekilmez).
  - Silinmiş ilan: Mevcut `fk_favorites_listing ON DELETE CASCADE` ile otomatik temizlenir.
- **Mükerrer kayıt koruması:** `AddFavoriteAsync` tek transaction içinde `INSERT ... ON CONFLICT (user_id, listing_id) DO NOTHING RETURNING` çalıştırır; yeni ekleme (`Added`), zaten mevcut olma (`AlreadyExists`) ve görünmez ilan/pasif kullanıcı (`ListingNotVisible`) durumlarını kesin olarak ayırır.
- **Kullanıcı izolasyonu:** Tüm okuma ve silme sorguları `user_id = @user_id` ile sınırlıdır; başka kullanıcının favorileri okunamaz veya silinemez.

### 3. UI Entegrasyonu
- **`FavoritesControl`:** PostgreSQL modunda `FavoriteService` ile bağlandı. İstatistik kartları (`Toplam`, `Aktif`, `Yayında Değil + Satıldı`) ve durum sekmeleri (`Tümü`, `Aktif`, `Yayında Değil`, `Satıldı`) ortak `FavoriteDisplayCategory` kuralıyla hizalanarak Faz 6.4.1'deki sayım/sekme tutarsızlığı giderildi. Görünür olmayan favorilerde detay açma engellendi; favoriden çıkarma etkinleştirildi.
- **`HomeControl` & `ListingCardControl`:** Kalp butonları PostgreSQL modunda etkinleştirildi; aynı ilana yönelik eşzamanlı çift tıklama `_inFlightFavoriteIds` ve `SetFavoriteBusy` ile sınırlandırıldı. Başarısız işlemde kalp ikonu PostgreSQL'in döndürdüğü otoriter duruma geri çekilir.
- **`ListingDetailForm` & `MainForm`:** `ListingDetailForm` üzerinde PostgreSQL favori ekleme/kaldırma etkinleştirildi (Mock ve Admin overload'ları korundu). `MainForm` üzerinde `Favorilerim` sekmesi etkinleştirildi; detay ekranı veya favoriler ekranı üzerinden yapılan değişiklikler ana sayfa kartlarıyla senkronize edildi. `Profilim` sekmesi Faz 6.4.6 için korundu.

### 4. Kontrollü Native Favori Smoke Testi (Fixture ve Cleanup)

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_favorite_smoke.ps1 -Configuration Release -AllowWrite
```

- Varsayılan olarak `-AllowWrite` olmadan çalışmaz.
- Mevcut seed favorilerine dokunmaz; iki aktif standart kullanıcı (`userA`, `userB`) ve tek bir geçici ilan fixture'ı üzerinde 10 senaryoyu (ekleme, mükerrer koruma, tekil/toplu okuma, kullanıcı izolasyonu, kaldırma, tekrarlanan kaldırma, görünmez ilana ekleme engeli, pasifleştirilen ilanda favori koruması ve kapak gizliliği, görünmez favori kaldırma, `ON DELETE CASCADE`) doğrular ve `finally` bloğunda garantili temizlik yapar.

### 5. Doğrulama Sonuçları (Faz 6.4.5)

#### A. Doğrulanmış Native ve Otomatik Test Sonuçları
- **`test_favorite_smoke.ps1 -Configuration Release -AllowWrite`:** **PASS** (`Process Exit Code: 0`)
  - Canlı PostgreSQL favori senaryoları: **10/10 PASS** (ekleme, mükerrer koruma, tekil/toplu okuma, kullanıcı izolasyonu, kaldırma, tekrarlanan kaldırma, görünmez ilana ekleme engeli, pasifleştirilen ilanda favori koruması ve kapak gizliliği, görünmez favori kaldırma, `ON DELETE CASCADE`)
  - Geçici ilan `listing_id = 1074` ve ilişkili favorilerin temizliği: **PASS**
  - `Resource Disposal`: **Completed**
- **Hedefli çevrimdışı testler:** **8/8 PASS**
- **Debug ve Release MSBuild:** `0` hata, `0` uyarı

#### B. Kullanıcı Tarafından Onaylanan Manuel WinForms Testleri
Aşağıdaki senaryolar kullanıcı tarafından canlı WinForms uygulamasında doğrulanmış ve onaylanmıştır:
- Gerçek kullanıcı girişi ve ana sayfadan ilanı favoriye ekleme.
- `Favorilerim` ekranında favorilerin görüntülenmesi ve istatistik/sekme sayaç tutarlılığı.
- İlan detay ekranından favoriden kaldırma.
- Ana sayfada ilgili ilanın kalp durumunun senkronize olarak güncellenmesi.

#### C. Sonraki Fazlara Bırakılan Kapsam ve Kontrollü Testler
- `Profilim` ve parola değiştirme ekranı entegrasyonu: **Faz 6.4.6** kapsamında gerçekleştirilecektir.
- Kapsamlı regresyon testleri ve eşzamanlı görünürlük değişikliği testleri (pasif katalog, uzun süreli bellek/GDI+ ve aktif oturum rol değişikliği ile birlikte): **Faz 6.4.7** kontrollü test kapsamına bırakılmıştır.

---

## Faz 6.4.6 — PostgreSQL Profil, Parola ve Oturum Yönetimi

### 1. Repository ve Service Sözleşmeleri
- **Yeni model dosyası:** `Models/ProfileModels.cs` (`UserProfileModel`, `UserProfileStatistics`, `ProfileUpdateRequest`, `ProfileLoadResult`, `ProfileUpdateResult`, `ProfilePasswordChangeResult`, `ProfileUpdateDbResult`).
- **Yeni repository (`Data/Postgres/ProfileRepository.cs`):**
  - `GetUserProfileAsync`: `public.users` üzerinden yalnızca profil sütunlarını okur (`password_hash` kesinlikle SELECT edilmez).
  - `GetUserStatisticsAsync`: `public.vw_user_listing_statistics` üzerinden `BIGINT` (`long`) ilan ve favori sayaçlarını okur.
  - `UpdateUserProfileAsync`: `ReadCommitted` transaction içinde yalnızca `first_name`, `last_name`, `email`, `phone` sütunlarını günceller (`WHERE user_id = @user_id AND status = 'Active' AND role = 'User'`), `RETURNING` ile güncel satırı döndürür. `created_at` ve `updated_at` manuel değiştirilmez (`updated_at` mevcut trigger ile güncellenir). Mükerrer e-posta benzersizliği PostgreSQL `uidx_users_email_lower` (`SQLSTATE 23505`) ile garanti edilir.
- **Yeni servis (`Services/ProfileService.cs`):**
  - `GetCurrentProfileAsync`, `GetCurrentStatisticsAsync`, `UpdateCurrentProfileAsync`, `ChangeCurrentPasswordAsync`.
  - Kullanıcı kimliği yalnızca doğrulanmış `SessionContext.UserId` üzerinden alınır; her korumalı işlemde `User` rolü ve canlı `ValidateCurrentSessionAsync()` doğrulanır.
  - `AppServiceContainer.ProfileRepository` ve `AppServiceContainer.ProfileService` üzerinden bağlandı.

### 2. Kullanıcı İstatistikleri ve Semantik Ayrım
- `ProfileControl` üzerindeki 4 istatistik kartı `vw_user_listing_statistics` View kolonlarına bağlandı:
  - **Toplam İlan:** `total_listings` (`İlanlarım -> Tümü`)
  - **Aktif İlan:** `active_listings` (`status = 'Active'`, `İlanlarım -> Aktif` sekmesi ile tutarlı; `visible_listings` ile fark oluştuğunda araç ipucu/tooltip üzerinde ayrı ayrı gösterilir)
  - **Satılan Araç:** `sold_listings` (`İlanlarım -> Satıldı`)
  - **Favori Sayısı:** `favorite_count` (`Favorilerim -> Tümü`)

### 3. SessionContext ve SessionManager Senkronizasyonu
- `SessionContext` immutable yapısını korur; yeni `WithUpdatedProfile(firstName, lastName, email)` metodu `SessionId`, `UserId`, `Role`, `IsPreviewSession` ve `AuthenticatedAtUtc` değerlerini koruyarak yeni immutable kopya üretir.
- `SessionManager.RefreshCurrentSessionProfile(expectedSessionId, firstName, lastName, email)` thread-safe lock altında `SessionId` eşleşmesini doğrular, eşleşiyorsa oturumu yeniler ve mevcut `SessionChanged` olayını yayınlar; eski async işlemler yeni bir kullanıcı oturumunu değiştiremez.
- `MainForm` mevcut `SessionChanged` aboneliği ile üst başlıktaki kullanıcı adını anında günceller. Commit başarısızsa oturum değiştirilmez; belirsiz commit durumunda otomatik yeniden yazma yapılmaz, PostgreSQL'den güncel profil okunur.

### 4. Parola Değiştirme Entegrasyonu
- `ProfileService.ChangeCurrentPasswordAsync`, Faz 6.3'te geliştirilen mevcut `IAuthService.ChangePasswordAsync` metodunu doğrudan yeniden kullanır (PBKDF2-HMAC-SHA256, 600.000 iterasyon, mevcut `AuthRepository.UpdatePasswordHashAtomicAsync` atomik CAS güncellemesi).
- Parolalar kesinlikle trim edilmez, loglanmaz ve UI modelinde saklanmaz; işlem sonunda parola alanları her durumda temizlenir.
- **Oturum davranışı:** Başarılı parola değişikliği mevcut oturumu sonlandırmaz (`AuthService` sözleşmesi gereği kullanıcı oturumu açık kalır; sonraki girişlerde yeni parola kullanılır). Hesap eşzamanlı olarak pasifleştirilmişse `AuthService` oturumu sonlandırır ve `MainForm` güvenli şekilde `LoginForm`'a döner.

### 5. UI Entegrasyonu
- **`ProfileControl`:** PostgreSQL modunda `ProfileService` ile bağlandı; önizleme rozeti gizlendi; kişisel bilgi düzenleme/kaydetme/iptal, `HasUnsavedProfileChanges`, gerçek istatistik kartları ve parola değiştirme etkinleştirildi. Mock constructor/setter uyumluluğu korundu.
- **`MainForm`:** `Profilim` menüsü PostgreSQL modunda etkinleştirildi; böylece tüm standart kullanıcı ekranları (`Ana Sayfa`, `İlanlarım`, `İlan Ver`, `Favorilerim`, `Profilim`) gerçek PostgreSQL backend'ine bağlanmış oldu.

### 6. Kontrollü Native Profil Smoke Testi (Fixture ve Cleanup)

```powershell
powershell -ExecutionPolicy Bypass -File database\setup\test_profile_smoke.ps1 -Configuration Release -AllowWrite
```

- Varsayılan olarak `-AllowWrite` olmadan çalışmaz; mevcut seed hesaplarına dokunmaz.
- Benzersiz e-postalı tek bir geçici standart kullanıcıyı gerçek `AuthService.RegisterAsync` ile oluşturur, gerçek `AuthService.LoginAsync` ile oturum açar, 12 senaryoyu (profil/istatistik okuma, ad/soyad/telefon/e-posta güncelleme, `SessionId`/`AuthenticatedAtUtc` korunumu, mükerrer e-posta `23505`, rol/durum koruması, yanlış/geçerli parola değiştirme, eski parola reddi, yeni parola girişi, eski hash atomik CAS reddi, temizlik) doğrular ve `finally` bloğunda garantili temizlik yapar. Test parolaları ve hash değerleri çıktıya yazılmaz.

### 7. Doğrulama Sonuçları (Faz 6.4.6)

#### A. Doğrulanmış Native ve Otomatik Test Sonuçları
- **`test_profile_smoke.ps1 -Configuration Release -AllowWrite`:** **PASS** (`Process Exit Code: 0`)
  - Canlı PostgreSQL profil/parola senaryoları: **12/12 PASS**
  - Gerçek `AuthService` authentication (`LoginAsync`): **PASS**
  - Profil ve `SessionManager` senkronizasyonu (`SessionId` / `AuthenticatedAtUtc` korunumu): **PASS**
  - `Duplicate Email 23505`: **PASS**
  - `Role/Status Guard`: **PASS**
  - Parola değiştirme (`PBKDF2-HMAC-SHA256`, 600.000 iterasyon): **PASS**
  - Eski parola reddi ve yeni e-posta/parolayla giriş: **PASS**
  - `Stale Hash CAS Guard`: **PASS**
  - Geçici kullanıcı temizliği (`user_id = 123`): **PASS**
  - `Resource Disposal`: **Completed**
- **Hedefli çevrimdışı testler:** **7/7 PASS**
- **Debug ve Release MSBuild:** `0` hata, `0` uyarı

#### B. Kullanıcı Tarafından Onaylanan Manuel WinForms Testleri
Aşağıdaki senaryolar kullanıcı tarafından canlı WinForms uygulamasında doğrulanmış ve onaylanmıştır:
- Gerçek standart kullanıcı girişi ve `Profilim` ekranı açılışı.
- Kullanıcı istatistiklerinin görüntülenmesi.
- Ad, soyad veya telefon güncelleme ve `MainForm` üst başlığındaki kullanıcı adının anında güncellenmesi.
- E-posta değiştirme.
- Parola değiştirme.
- `Logout` sonrasında yeni e-posta ve yeni parolayla tekrar giriş.

#### C. Sonraki Fazlara Bırakılan Kapsam ve Kontrollü Testler
- Tüm standart kullanıcı ekranlarının (Faz 6.4.2–6.4.6) kapsamlı regresyon testleri, pasif katalog, eşzamanlı görünürlük değişikliği, uzun süreli bellek/GDI+ ve aktif oturum rol değişikliği testleri: **Faz 6.4.7** kapsamına bırakılmıştır.
