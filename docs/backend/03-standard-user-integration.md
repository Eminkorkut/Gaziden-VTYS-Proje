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
