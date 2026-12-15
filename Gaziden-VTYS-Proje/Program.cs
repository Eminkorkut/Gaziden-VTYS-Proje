using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Services;
using Npgsql;

namespace Gaziden_VTYS_Proje
{
    internal static class Program
    {
        private const string SmokeTestArgument = "--db-smoke-test";
        private const string CatalogSmokeTestArgument = "--catalog-smoke-test";
        private const string ListingReadSmokeTestArgument = "--listing-read-smoke-test";
        private const string ProvisionSeedPasswordArgument = "--provision-seed-password";
        private const string DiagnosticArgument = "--diagnostic";

        private static readonly UTF8Encoding StrictUtf8NoBom = new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// --db-smoke-test argümanı verildiğinde WinForms açılmadan salt okunur PostgreSQL bağlantı testi çalıştırır.
        /// --provision-seed-password argümanı verildiğinde stdin üzerinden seçili seed placeholder hesabına PBKDF2 hash atar.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (HasArgument(args, SmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                return RunDatabaseSmokeTest();
            }

            if (HasArgument(args, CatalogSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                return RunCatalogSmokeTest();
            }

            if (HasArgument(args, ListingReadSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                return RunListingReadSmokeTest();
            }

            if (HasArgument(args, ProvisionSeedPasswordArgument))
            {
                ConfigureCliUtf8Streams();
                bool diagnosticMode = HasArgument(args, DiagnosticArgument);
                return RunSeedPasswordProvisioning(diagnosticMode);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppServiceContainer serviceContainer;
            try
            {
                serviceContainer = AppServiceContainer.CreateFromEnvironment();
            }
            catch (Exception ex)
            {
                string message = ex is InvalidOperationException
                    ? ex.Message
                    : PostgresErrorTranslator.Translate(ex).UserMessage;

                MessageBox.Show(
                    "Veri tabanı yapılandırması yüklenemedi.\n\n" +
                    message +
                    "\n\nLütfen GAZIDEN_DB_CONN ortam değişkenini geçerli gaziden_app bağlantı bilgileriyle yapılandırıp uygulamayı yeniden başlatın.",
                    "Gaziden — Yapılandırma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }

            using (serviceContainer)
            {
                Application.Run(new LoginForm(serviceContainer));
            }

            return 0;
        }

        private static bool HasArgument(string[] args, string expectedArgument)
        {
            if (args == null || args.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], expectedArgument, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static int RunDatabaseSmokeTest()
        {
            AppServiceContainer container = null;
            try
            {
                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                WriteCheckpoint("CHECKPOINT 1: Database configuration loaded");
                Console.WriteLine("Config               : " + config.ToSafeSummary());

                container = new AppServiceContainer(config);
                WriteCheckpoint("CHECKPOINT 2: AppServiceContainer and NpgsqlDataSource created");

                DbSmokeTestResult result = container.ConnectionFactory
                    .RunSmokeTestAsync(WriteCheckpoint)
                    .GetAwaiter()
                    .GetResult();

                Console.WriteLine("Database             : " + (result.DatabaseName ?? "-"));
                Console.WriteLine("Current User         : " + (result.CurrentUser ?? "-"));
                Console.WriteLine("PostgreSQL Version   : " + (result.ServerVersion ?? "-"));
                Console.WriteLine("Transaction Isolation: " + (result.TransactionIsolation ?? "-"));
                Console.WriteLine("Connection Pooling   : " + config.PoolingEnabled);
                Console.WriteLine("SELECT 1             : " + result.SelectOneResult);
                Console.WriteLine("vw_visible_listings  : " + result.VisibleListingsCount);

                if (result.IsSuccess)
                {
                    Console.WriteLine("SMOKE TEST: PASS");
                    return 0;
                }

                Console.Error.WriteLine("SMOKE TEST: FAIL -> " + (result.ErrorMessage ?? "Bilinmeyen hata."));
                return 1;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                    WriteCheckpoint("CHECKPOINT 8: Resource disposal completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static void ConfigureCliUtf8Streams()
        {
            try
            {
                Console.InputEncoding = StrictUtf8NoBom;
            }
            catch (IOException)
            {
                // WinExe sürecinde bağlı konsol tutamacı yoksa standart akışlar doğrudan açılır.
            }

            try
            {
                Console.OutputEncoding = StrictUtf8NoBom;
            }
            catch (IOException)
            {
                // WinExe sürecinde bağlı konsol tutamacı yoksa standart akışlar doğrudan açılır.
            }

            Stream stdout = Console.OpenStandardOutput();
            if (stdout != null && stdout != Stream.Null)
            {
                StreamWriter outWriter = new StreamWriter(stdout, StrictUtf8NoBom);
                outWriter.AutoFlush = true;
                Console.SetOut(outWriter);
            }

            Stream stderr = Console.OpenStandardError();
            if (stderr != null && stderr != Stream.Null)
            {
                StreamWriter errWriter = new StreamWriter(stderr, StrictUtf8NoBom);
                errWriter.AutoFlush = true;
                Console.SetError(errWriter);
            }
        }

        private static StreamReader OpenStrictUtf8StdinReader()
        {
            Stream stdin = Console.OpenStandardInput();
            return new StreamReader(
                stdin,
                StrictUtf8NoBom,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);
        }

        private static int RunSeedPasswordProvisioning(bool diagnosticMode)
        {
            if (diagnosticMode)
            {
                return RunSeedPasswordProvisioningDiagnostic();
            }

            AppServiceContainer container = null;
            try
            {
                string emailLine;
                string passwordLine;
                using (StreamReader stdinReader = OpenStrictUtf8StdinReader())
                {
                    emailLine = stdinReader.ReadLine();
                    passwordLine = stdinReader.ReadLine();
                }

                string normalizedEmail = emailLine == null ? string.Empty : emailLine.Trim();
                if (!UserValidationHelper.IsValidEmail(normalizedEmail))
                {
                    Console.Error.WriteLine("SEED PROVISIONING: FAIL -> Geçerli bir e-posta adresi girilmelidir.");
                    return 1;
                }

                string passwordError = UserValidationHelper.ValidatePassword(passwordLine);
                if (passwordError != null)
                {
                    Console.Error.WriteLine("SEED PROVISIONING: FAIL -> " + passwordError);
                    return 1;
                }

                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                container = new AppServiceContainer(config);

                string passwordHash = container.PasswordHasher.HashPassword(passwordLine);
                bool updated = container.AuthRepository
                    .ProvisionSeedPasswordAsync(normalizedEmail, passwordHash)
                    .GetAwaiter()
                    .GetResult();

                if (updated)
                {
                    Console.WriteLine("SEED PROVISIONING: PASS -> '" + normalizedEmail + "' için PBKDF2-HMAC-SHA256 parola hash'i atandı.");
                    return 0;
                }

                Console.Error.WriteLine(
                    "SEED PROVISIONING: FAIL -> '" + normalizedEmail +
                    "' hesabı bulunamadı veya mevcut parola zaten Faz 4 placeholder değerinde değil.");
                return 1;
            }
            catch (DecoderFallbackException)
            {
                Console.Error.WriteLine("SEED PROVISIONING: FAIL -> Geçersiz UTF-8 girdi verisi algılandı.");
                return 1;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("SEED PROVISIONING: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("SEED PROVISIONING: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunSeedPasswordProvisioningDiagnostic()
        {
            AppServiceContainer container = null;
            try
            {
                string emailLine;
                using (StreamReader stdinReader = OpenStrictUtf8StdinReader())
                {
                    emailLine = stdinReader.ReadLine();
                }

                string rawEmail = emailLine ?? string.Empty;
                string normalizedEmail = rawEmail.Trim();

                Encoding inputEncoding = StrictUtf8NoBom;
                List<string> nonAsciiEntries = new List<string>();
                int formatCharCount = 0;
                bool hasUFeff = false;
                bool hasU200B = false;

                for (int i = 0; i < rawEmail.Length; i++)
                {
                    char ch = rawEmail[i];
                    int codePoint = (int)ch;
                    UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(ch);

                    if (category == UnicodeCategory.Format)
                    {
                        formatCharCount++;
                    }

                    if (codePoint == 0xFEFF)
                    {
                        hasUFeff = true;
                    }
                    else if (codePoint == 0x200B)
                    {
                        hasU200B = true;
                    }

                    if (codePoint < 0x20 || codePoint > 0x7E)
                    {
                        nonAsciiEntries.Add(string.Format(
                            CultureInfo.InvariantCulture,
                            "U+{0:X4}@{1}",
                            codePoint,
                            i));
                    }
                }

                bool isValidEmail = UserValidationHelper.IsValidEmail(normalizedEmail);

                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "[DIAG] Input Encoding                    : {0} (CodePage={1}, PreambleLen={2})",
                    inputEncoding.WebName,
                    inputEncoding.CodePage,
                    inputEncoding.GetPreamble().Length));
                Console.WriteLine("[DIAG] Email Length Before Trim          : " + rawEmail.Length);
                Console.WriteLine("[DIAG] Email Length After Trim           : " + normalizedEmail.Length);
                Console.WriteLine("[DIAG] Non-ASCII Code Points             : " + (nonAsciiEntries.Count > 0 ? string.Join(", ", nonAsciiEntries.ToArray()) : "NONE"));
                Console.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "[DIAG] Unicode Format Characters         : Count={0}, HasUFEFF={1}, HasU200B={2}",
                    formatCharCount,
                    hasUFeff,
                    hasU200B));
                Console.WriteLine("[DIAG] Email Validation Result           : " + isValidEmail);
                Console.WriteLine("[DIAG] Placeholder Length                : " + AuthRepository.SeedPasswordPlaceholder.Length);

                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                Console.WriteLine("[DIAG] Safe Config Summary               : " + config.ToSafeSummary());

                container = new AppServiceContainer(config);
                SeedProvisioningDiagnosticInfo dbDiag = container.AuthRepository
                    .DiagnoseSeedProvisioningAsync(normalizedEmail)
                    .GetAwaiter()
                    .GetResult();

                Console.WriteLine("[DIAG] Database Identity                 : " + (dbDiag.DatabaseName ?? "-"));
                Console.WriteLine("[DIAG] Current User                      : " + (dbDiag.CurrentUser ?? "-"));
                Console.WriteLine("[DIAG] Current Schema                    : " + (dbDiag.CurrentSchema ?? "-"));
                Console.WriteLine("[DIAG] Search Path                       : " + (dbDiag.SearchPath ?? "-"));
                Console.WriteLine("[DIAG] Server Port                       : " + dbDiag.ServerPort);
                Console.WriteLine("[DIAG] Email Match Count                 : " + dbDiag.EmailMatchCount);
                Console.WriteLine("[DIAG] Email And Placeholder Match Count : " + dbDiag.EmailAndPlaceholderMatchCount);
                Console.WriteLine("SEED PROVISIONING DIAGNOSTIC: COMPLETE (UPDATE calistirilmadi)");
                return 0;
            }
            catch (DecoderFallbackException)
            {
                Console.Error.WriteLine("SEED PROVISIONING DIAGNOSTIC: FAIL -> Geçersiz UTF-8 girdi verisi algılandı.");
                return 1;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("SEED PROVISIONING DIAGNOSTIC: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("SEED PROVISIONING DIAGNOSTIC: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunCatalogSmokeTest()
        {
            AppServiceContainer container = null;
            try
            {
                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                Console.WriteLine("[CATALOG] Config                 : " + config.ToSafeSummary());

                container = new AppServiceContainer(config);

                DbSmokeTestResult connCheck = container.ConnectionFactory
                    .RunSmokeTestAsync()
                    .GetAwaiter()
                    .GetResult();
                if (!connCheck.IsSuccess)
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> " + (connCheck.ErrorMessage ?? "Bağlantı doğrulanamadı."));
                    return 1;
                }

                Console.WriteLine("[CATALOG] Database / Role        : " + connCheck.DatabaseName + " / " + connCheck.CurrentUser);

                CatalogRepository repo = container.CatalogRepository;

                List<VehicleBrandModel> activeBrands = repo.GetActiveBrandsAsync(false).GetAwaiter().GetResult();
                List<VehicleBrandModel> activeBrandsWithModels = repo.GetActiveBrandsAsync(true).GetAwaiter().GetResult();
                if (activeBrands.Count == 0 || activeBrandsWithModels.Count == 0 || activeBrandsWithModels.Count > activeBrands.Count)
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Aktif marka sayıları beklenmeyen durumda.");
                    return 1;
                }

                if (HasDuplicateIds(activeBrands, b => b.Id) || HasDuplicateIds(activeBrandsWithModels, b => b.Id))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Aktif marka listesinde mükerrer kayıt tespit edildi.");
                    return 1;
                }

                Console.WriteLine("[CATALOG] Active Brands          : " + activeBrands.Count + " (WithActiveModel=" + activeBrandsWithModels.Count + ")");

                VehicleBrandModel sampleBrand = activeBrandsWithModels[0];
                List<VehicleModelEntry> sampleModels = repo.GetActiveModelsByBrandIdAsync(sampleBrand.Id).GetAwaiter().GetResult();
                if (sampleModels.Count == 0 || HasDuplicateIds(sampleModels, m => m.Id))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Seçilen marka için aktif modeller doğrulanamadı.");
                    return 1;
                }

                foreach (VehicleModelEntry model in sampleModels)
                {
                    if (model.BrandId != sampleBrand.Id || !model.IsActive)
                    {
                        Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Aktif model marka/aktiflik tutarsızlığı.");
                        return 1;
                    }
                }

                Console.WriteLine("[CATALOG] Active Models (" + sampleBrand.Name + ") : " + sampleModels.Count);

                // Mevcut veride pasif marka varsa (veri degistirmeden) yeni ilan modeli donmedigini dogrula
                int? existingInactiveBrandId = FindAnyInactiveBrandIdReadOnly(container.ConnectionFactory);
                if (existingInactiveBrandId.HasValue)
                {
                    List<VehicleModelEntry> inactiveBrandModels = repo.GetActiveModelsByBrandIdAsync(existingInactiveBrandId.Value).GetAwaiter().GetResult();
                    if (inactiveBrandModels.Count != 0)
                    {
                        Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Pasif marka için aktif model döndürüldü.");
                        return 1;
                    }

                    Console.WriteLine("[CATALOG] Inactive Brand Guard   : PASS (brand_id=" + existingInactiveBrandId.Value + ", models=0)");
                }
                else
                {
                    Console.WriteLine("[CATALOG] Inactive Brand Guard   : SKIPPED (Mevcut veride pasif marka kaydı bulunmuyor; canlı veri değiştirilmedi)");
                }

                List<VehicleCategoryModel> activeCategories = repo.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                if (activeCategories.Count == 0 || HasDuplicateIds(activeCategories, c => c.CategoryId))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Aktif araç kategorileri doğrulanamadı.");
                    return 1;
                }

                Console.WriteLine("[CATALOG] Active Categories      : " + activeCategories.Count);

                List<CityModel> cities = repo.GetCitiesAsync().GetAwaiter().GetResult();
                if (cities.Count == 0 || HasDuplicateIds(cities, c => c.CityId))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Şehir listesi doğrulanamadı.");
                    return 1;
                }

                foreach (CityModel city in cities)
                {
                    if (string.IsNullOrEmpty(city.PlateCode) || city.PlateCode.Length != 2)
                    {
                        Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Plaka kodu 2 karakter korunmadı (" + city.Name + ").");
                        return 1;
                    }
                }

                Console.WriteLine("[CATALOG] Cities                 : " + cities.Count + " (Sample=" + cities[0].Name + "/" + cities[0].PlateCode + ")");

                CityModel sampleCity = cities[0];
                List<DistrictModel> districts = repo.GetDistrictsByCityIdAsync(sampleCity.CityId).GetAwaiter().GetResult();
                if (districts.Count == 0 || HasDuplicateIds(districts, d => d.DistrictId))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> İlçe listesi doğrulanamadı.");
                    return 1;
                }

                foreach (DistrictModel district in districts)
                {
                    if (district.CityId != sampleCity.CityId)
                    {
                        Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> İlçe şehir eşleşmesi bozuk.");
                        return 1;
                    }
                }

                Console.WriteLine("[CATALOG] Districts (" + sampleCity.Name + ")    : " + districts.Count);

                List<VehicleBrandModel> filterBrands = repo.GetFilterBrandsAsync().GetAwaiter().GetResult();
                if (HasDuplicateIds(filterBrands, b => b.Id) || (connCheck.VisibleListingsCount > 0 && filterBrands.Count == 0))
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Ana sayfa filtre markaları doğrulanamadı.");
                    return 1;
                }

                Console.WriteLine("[CATALOG] Filter Brands          : " + filterBrands.Count + " (vw_visible_listings=" + connCheck.VisibleListingsCount + ")");

                if (filterBrands.Count > 0)
                {
                    VehicleBrandModel sampleFilterBrand = filterBrands[0];
                    List<VehicleModelEntry> filterModels = repo.GetFilterModelsByBrandIdAsync(sampleFilterBrand.Id).GetAwaiter().GetResult();
                    if (filterModels.Count == 0 || HasDuplicateIds(filterModels, m => m.Id))
                    {
                        Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Ana sayfa filtre modelleri doğrulanamadı.");
                        return 1;
                    }

                    foreach (VehicleModelEntry fm in filterModels)
                    {
                        if (fm.BrandId != sampleFilterBrand.Id)
                        {
                            Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Filtre modeli başka markaya ait.");
                            return 1;
                        }
                    }

                    Console.WriteLine("[CATALOG] Filter Models (" + sampleFilterBrand.Name + ") : " + filterModels.Count);
                }

                VehicleBrandModel brandById = repo.GetBrandByIdAsync(sampleBrand.Id).GetAwaiter().GetResult();
                VehicleModelEntry modelById = repo.GetModelByIdAsync(sampleModels[0].Id).GetAwaiter().GetResult();
                VehicleCategoryModel catById = repo.GetCategoryByIdAsync(activeCategories[0].CategoryId).GetAwaiter().GetResult();
                if (brandById == null || brandById.Id != sampleBrand.Id ||
                    modelById == null || modelById.Id != sampleModels[0].Id ||
                    catById == null || catById.CategoryId != activeCategories[0].CategoryId)
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Geçerli ID tekil referans çözümleme başarısız.");
                    return 1;
                }

                VehicleBrandModel missingBrand = repo.GetBrandByIdAsync(int.MaxValue).GetAwaiter().GetResult();
                VehicleModelEntry missingModel = repo.GetModelByIdAsync(int.MaxValue).GetAwaiter().GetResult();
                VehicleCategoryModel missingCat = repo.GetCategoryByIdAsync(int.MaxValue).GetAwaiter().GetResult();
                if (missingBrand != null || missingModel != null || missingCat != null)
                {
                    Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> Bulunmayan ID için null döndürülmedi.");
                    return 1;
                }

                Console.WriteLine("[CATALOG] Reference ById Checks  : PASS (Found & NotFound)");
                Console.WriteLine("CATALOG SMOKE TEST: PASS");
                return 0;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("CATALOG SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[CATALOG] Resource Disposal      : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunListingReadSmokeTest()
        {
            AppServiceContainer container = null;
            try
            {
                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                Console.WriteLine("[LISTING-READ] Config               : " + config.ToSafeSummary());

                container = new AppServiceContainer(config);

                DbSmokeTestResult connCheck = container.ConnectionFactory
                    .RunSmokeTestAsync()
                    .GetAwaiter()
                    .GetResult();
                if (!connCheck.IsSuccess)
                {
                    Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> " + (connCheck.ErrorMessage ?? "Bağlantı doğrulanamadı."));
                    return 1;
                }

                Console.WriteLine("[LISTING-READ] Database / Role      : " + connCheck.DatabaseName + " / " + connCheck.CurrentUser);

                ListingRepository listingRepo = container.ListingRepository;
                FavoriteRepository favoriteRepo = container.FavoriteRepository;

                long viewCount = listingRepo.GetVisibleListingsCountAsync().GetAwaiter().GetResult();
                List<ListingPreviewModel> visibleListings = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria()).GetAwaiter().GetResult();
                if (visibleListings.Count != viewCount || visibleListings.Count != connCheck.VisibleListingsCount)
                {
                    Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Görünür ilan sayısı vw_visible_listings ile uyuşmuyor.");
                    return 1;
                }

                foreach (ListingPreviewModel item in visibleListings)
                {
                    if (item.Status != ListingStatus.Active || item.ModerationStatus != ListingModerationStatus.Unrestricted)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Görünür listede Inactive/Sold/Restricted ilan bulundu (#" + item.Id + ").");
                        return 1;
                    }
                }

                Console.WriteLine("[LISTING-READ] Visible Listings     : " + visibleListings.Count + " (vw_visible_listings=" + viewCount + ")");

                // Pasif kullanıcı ilanının görünür listede olmadığını doğrula
                int? passiveOwnerListingId = FindAnyHiddenOrPassiveOwnerListingIdReadOnly(container.ConnectionFactory);
                if (passiveOwnerListingId.HasValue)
                {
                    for (int i = 0; i < visibleListings.Count; i++)
                    {
                        if (visibleListings[i].Id == passiveOwnerListingId.Value)
                        {
                            Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Görünür olmayan ilan ana sayfa listesinde yer aldı (#" + passiveOwnerListingId.Value + ").");
                            return 1;
                        }
                    }

                    ListingDetailModel hiddenDetail = listingRepo.GetVisibleListingDetailByIdAsync(passiveOwnerListingId.Value).GetAwaiter().GetResult();
                    if (hiddenDetail != null)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Görünür olmayan ilan detayına erişim engellenmedi (#" + passiveOwnerListingId.Value + ").");
                        return 1;
                    }

                    Console.WriteLine("[LISTING-READ] Hidden Listing Guard : PASS (listing_id=" + passiveOwnerListingId.Value + " -> null)");
                }
                else
                {
                    Console.WriteLine("[LISTING-READ] Hidden Listing Guard : SKIPPED (Mevcut veride görünür olmayan ilan bulunamadı)");
                }

                if (visibleListings.Count > 0)
                {
                    ListingPreviewModel sample = visibleListings[0];

                    // Marka, model, fiyat, yıl, yakıt, vites, şehir filtreleri
                    List<ListingPreviewModel> byBrand = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { BrandId = sample.BrandId }).GetAwaiter().GetResult();
                    List<ListingPreviewModel> byModel = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { BrandId = sample.BrandId, ModelId = sample.VehicleModelId }).GetAwaiter().GetResult();
                    List<ListingPreviewModel> bySpecs = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria
                    {
                        MinPrice = sample.Price,
                        MaxPrice = sample.Price,
                        MinModelYear = sample.ModelYear,
                        MaxModelYear = sample.ModelYear,
                        FuelType = sample.FuelType,
                        Transmission = sample.Transmission,
                        CityId = sample.CityId
                    }).GetAwaiter().GetResult();

                    if (byBrand.Count == 0 || byModel.Count == 0 || bySpecs.Count == 0)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Filtreleme sorguları beklenen kaydı döndürmedi.");
                        return 1;
                    }

                    // Arama testi
                    List<ListingPreviewModel> bySearch = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { SearchQuery = sample.Brand }).GetAwaiter().GetResult();
                    if (bySearch.Count == 0)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Arama sorgusu sonuç döndürmedi.");
                        return 1;
                    }

                    // Sıralama seçenekleri testi
                    List<ListingPreviewModel> priceAsc = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { SortBy = ListingSortOption.PriceAsc }).GetAwaiter().GetResult();
                    List<ListingPreviewModel> priceDesc = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { SortBy = ListingSortOption.PriceDesc }).GetAwaiter().GetResult();
                    if (priceAsc.Count != visibleListings.Count || priceDesc.Count != visibleListings.Count ||
                        (priceAsc.Count > 1 && priceAsc[0].Price > priceAsc[priceAsc.Count - 1].Price) ||
                        (priceDesc.Count > 1 && priceDesc[0].Price < priceDesc[priceDesc.Count - 1].Price))
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Sıralama doğrulaması başarısız.");
                        return 1;
                    }

                    // Boş sonuç testi
                    List<ListingPreviewModel> emptyResult = listingRepo.GetVisibleListingsAsync(new ListingFilterCriteria { SearchQuery = "__NO_MATCH_GAZIDEN_999999__" }).GetAwaiter().GetResult();
                    if (emptyResult.Count != 0)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Boş sonuç testi 0 dönmedi.");
                        return 1;
                    }

                    Console.WriteLine("[LISTING-READ] Filters/Search/Sort  : PASS (Brand=" + byBrand.Count + ", Model=" + byModel.Count + ", Empty=0)");

                    // Toplu kapak görseli + decode testi
                    int[] allIds = new int[visibleListings.Count];
                    for (int i = 0; i < visibleListings.Count; i++)
                    {
                        allIds[i] = visibleListings[i].Id;
                    }

                    Dictionary<int, ListingBinaryImage> covers = listingRepo.GetCoverImagesByListingIdsAsync(allIds).GetAwaiter().GetResult();
                    int decodedCount = 0;
                    foreach (ListingBinaryImage cov in covers.Values)
                    {
                        using (Bitmap bmp = ListingImageDecoder.DecodeToOwnedBitmap(cov.ImageData, ListingImageDecoder.DefaultCardMaxWidth, ListingImageDecoder.DefaultCardMaxHeight))
                        {
                            if (bmp != null)
                            {
                                decodedCount++;
                            }
                        }
                    }

                    if (covers.Count == 0 || decodedCount == 0)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Kapak görselleri okunamadı veya decode edilemedi.");
                        return 1;
                    }

                    Console.WriteLine("[LISTING-READ] Cover Batch/Decode   : PASS (Fetched=" + covers.Count + ", Decoded=" + decodedCount + ")");

                    // İlan detayı + galeri display_order sırası
                    ListingDetailModel detail = listingRepo.GetVisibleListingDetailByIdAsync(sample.Id).GetAwaiter().GetResult();
                    if (detail == null || detail.Preview == null || detail.Preview.Id != sample.Id)
                    {
                        Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Görünür ilan detayı okunamadı.");
                        return 1;
                    }

                    List<ListingBinaryImage> gallery = listingRepo.GetVisibleGalleryImagesByListingIdAsync(sample.Id).GetAwaiter().GetResult();
                    for (int i = 1; i < gallery.Count; i++)
                    {
                        if (gallery[i].DisplayOrder < gallery[i - 1].DisplayOrder)
                        {
                            Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Galeri display_order sırası bozuk.");
                            return 1;
                        }
                    }

                    Console.WriteLine("[LISTING-READ] Detail & Gallery     : PASS (Listing=#" + detail.Preview.Id + ", GalleryImages=" + gallery.Count + ")");

                    // Toplu favori ID sorgusu (salt okunur)
                    HashSet<int> favIds = favoriteRepo.GetFavoriteListingIdsAsync(sample.OwnerId, allIds).GetAwaiter().GetResult();
                    bool isFav = favoriteRepo.IsFavoriteAsync(sample.OwnerId, sample.Id).GetAwaiter().GetResult();
                    Console.WriteLine("[LISTING-READ] Favorites ReadOnly   : PASS (BatchCount=" + favIds.Count + ", SampleIsFav=" + isFav + ")");
                }

                // Bulunmayan ilan ID + iptal edilmiş CancellationToken testi
                ListingDetailModel missingDetail = listingRepo.GetVisibleListingDetailByIdAsync(int.MaxValue).GetAwaiter().GetResult();
                if (missingDetail != null)
                {
                    Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> Bulunmayan ID için null dönmedi.");
                    return 1;
                }

                bool cancelObserved = false;
                using (CancellationTokenSource cancelledCts = new CancellationTokenSource())
                {
                    cancelledCts.Cancel();
                    try
                    {
                        listingRepo.GetVisibleListingsCountAsync(cancelledCts.Token).GetAwaiter().GetResult();
                    }
                    catch (OperationCanceledException)
                    {
                        cancelObserved = true;
                    }
                }

                if (!cancelObserved)
                {
                    Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> CancellationToken iptali gözlemlenmedi.");
                    return 1;
                }

                Console.WriteLine("[LISTING-READ] MissingId & Cancel   : PASS");
                Console.WriteLine("LISTING READ SMOKE TEST: PASS");
                return 0;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("LISTING READ SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[LISTING-READ] Resource Disposal    : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int? FindAnyHiddenOrPassiveOwnerListingIdReadOnly(DbConnectionFactory factory)
        {
            const string sql = "SELECT d.listing_id FROM public.vw_listing_details d WHERE d.is_publicly_visible = FALSE ORDER BY d.listing_id ASC LIMIT 1;";
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            using (NpgsqlCommand cmd = factory.CreateCommand(conn, sql))
            {
                object scalar = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                if (scalar == null || scalar == DBNull.Value)
                {
                    return null;
                }

                return Convert.ToInt32(scalar);
            }
        }

        private static int? FindAnyInactiveBrandIdReadOnly(DbConnectionFactory factory)
        {
            const string sql = "SELECT b.brand_id FROM public.brands b WHERE b.is_active = FALSE LIMIT 1;";
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            using (NpgsqlCommand cmd = factory.CreateCommand(conn, sql))
            {
                object scalar = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                if (scalar == null || scalar == DBNull.Value)
                {
                    return null;
                }

                return Convert.ToInt32(scalar);
            }
        }

        private static bool HasDuplicateIds<T>(List<T> items, Func<T, int> idSelector)
        {
            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < items.Count; i++)
            {
                if (!seen.Add(idSelector(items[i])))
                {
                    return true;
                }
            }

            return false;
        }

        private static void WriteCheckpoint(string message)
        {
            Console.WriteLine(message);
            Console.Out.Flush();
        }
    }
}
