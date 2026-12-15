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
        private const string ListingWriteSmokeTestArgument = "--listing-write-smoke-test";
        private const string FavoriteSmokeTestArgument = "--favorite-smoke-test";
        private const string ProfileSmokeTestArgument = "--profile-smoke-test";
        private const string AllowWriteArgument = "--allow-write";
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

            if (HasArgument(args, ListingWriteSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunListingWriteSmokeTest(allowWrite);
            }

            if (HasArgument(args, FavoriteSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunFavoriteSmokeTest(allowWrite);
            }

            if (HasArgument(args, ProfileSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunProfileSmokeTest(allowWrite);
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

        private static int RunListingWriteSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine(
                    "LISTING WRITE SMOKE TEST: BLOCKED -> Yazma testi varsayılan olarak kapalıdır. " +
                    "Geçici test kaydı oluşturup temizlemek için --allow-write (veya -AllowWrite) ile açık onay verin.");
                return 1;
            }

            AppServiceContainer container = null;
            int committedListingId = 0;
            const int testActorUserId = 1;
            const int otherUserId = 2;

            try
            {
                DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
                Console.WriteLine("[LISTING-WRITE] Config                 : " + config.ToSafeSummary());

                container = new AppServiceContainer(config);

                DbSmokeTestResult connCheck = container.ConnectionFactory
                    .RunSmokeTestAsync()
                    .GetAwaiter()
                    .GetResult();
                if (!connCheck.IsSuccess)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> " + (connCheck.ErrorMessage ?? "Bağlantı doğrulanamadı."));
                    return 1;
                }

                Console.WriteLine("[LISTING-WRITE] Database / Role        : " + connCheck.DatabaseName + " / " + connCheck.CurrentUser);

                CatalogRepository catalogRepo = container.CatalogRepository;
                ListingRepository listingRepo = container.ListingRepository;

                List<VehicleCategoryModel> cats = catalogRepo.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                List<VehicleBrandModel> brands = catalogRepo.GetActiveBrandsAsync(true).GetAwaiter().GetResult();
                List<CityModel> cities = catalogRepo.GetCitiesAsync().GetAwaiter().GetResult();
                if (cats.Count == 0 || brands.Count == 0 || cities.Count == 0)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Test için aktif katalog verisi bulunamadı.");
                    return 1;
                }

                List<VehicleModelEntry> models = catalogRepo.GetActiveModelsByBrandIdAsync(brands[0].Id).GetAwaiter().GetResult();
                List<DistrictModel> districts = catalogRepo.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult();
                if (models.Count == 0 || districts.Count == 0)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Test için aktif model/ilçe bulunamadı.");
                    return 1;
                }

                byte[] validPng = Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+ip1sAAAAASUVORK5CYII=");

                CreateListingDbCommand createCmd = new CreateListingDbCommand
                {
                    ModelId = models[0].Id,
                    CategoryId = cats[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "SmokeTest Paketi",
                    ModelYear = (short)DateTime.Today.Year,
                    Mileage = 12500,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1500,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Gaziden Smoke Test Geçici İlan Kaydı",
                    Description = "Bu ilan Faz 6.4.4 otomatik yazma testi için geçici olarak oluşturulmuş olup test sonunda silinecektir.",
                    Price = 950000m,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    ImageData = new[] { validPng, validPng },
                    ImageFileNames = new[] { "smoke_cover.png", "smoke_side.png" },
                    ImageMimeTypes = new[] { ListingImageValidator.MimePng, ListingImageValidator.MimePng },
                    ImageDisplayOrders = new short[] { 1, 2 }
                };

                // BÖLÜM A: Aynı bağlantı + tek transaction üzerinde ROLLBACK testi
                using (NpgsqlConnection txConn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                using (NpgsqlTransaction tx = txConn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    CreateListingDbResult rbCreated = listingRepo
                        .CreateListingAsync(testActorUserId, createCmd, CancellationToken.None, txConn, tx)
                        .GetAwaiter()
                        .GetResult();
                    if (rbCreated.ListingId <= 0 || rbCreated.VehicleId <= 0)
                    {
                        Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Rollback testi geçerli ID döndürmedi.");
                        return 1;
                    }

                    listingRepo.ChangeListingStatusAsync(testActorUserId, rbCreated.ListingId, ListingStatus.Inactive, CancellationToken.None, txConn, tx).GetAwaiter().GetResult();
                    listingRepo.ChangeListingStatusAsync(testActorUserId, rbCreated.ListingId, ListingStatus.Active, CancellationToken.None, txConn, tx).GetAwaiter().GetResult();
                    listingRepo.ChangeListingStatusAsync(testActorUserId, rbCreated.ListingId, ListingStatus.Sold, CancellationToken.None, txConn, tx).GetAwaiter().GetResult();

                    // Sold -> Active reddi
                    bool soldRejected = false;
                    try
                    {
                        listingRepo.ChangeListingStatusAsync(testActorUserId, rbCreated.ListingId, ListingStatus.Active, CancellationToken.None, txConn, tx).GetAwaiter().GetResult();
                    }
                    catch (PostgresException pgEx)
                    {
                        soldRejected = pgEx.SqlState == "P0001";
                    }
                    if (!soldRejected)
                    {
                        Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Sold -> Active geçişi P0001 ile reddedilmedi.");
                        return 1;
                    }

                    tx.Rollback();
                }

                Console.WriteLine("[LISTING-WRITE] Phase A (Rollback TX)  : PASS (Create + Status + Sold Guard + Rollback)");

                // BÖLÜM B: Gerçek COMMIT + ertelenmiş constraint trigger doğrulaması + kontrollü CLEANUP
                CreateListingDbResult committed = listingRepo.CreateListingAsync(testActorUserId, createCmd).GetAwaiter().GetResult();
                committedListingId = committed.ListingId;
                Console.WriteLine("[LISTING-WRITE] Phase B Create Commit  : PASS (listing_id=" + committed.ListingId + ", vehicle_id=" + committed.VehicleId + ")");

                ListingDetailModel createdDetail = listingRepo.GetOwnerListingDetailByIdAsync(testActorUserId, committedListingId).GetAwaiter().GetResult();
                if (createdDetail == null || createdDetail.ConcurrencyUpdatedAt != null)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Yeni ilan detayı veya başlangıç NULL updated_at doğrulanamadı.");
                    return 1;
                }

                // NULL updated_at ile güncelleme (fotoğraf değiştirmeden)
                UpdateListingDbCommand upd1 = new UpdateListingDbCommand
                {
                    ListingId = committedListingId,
                    ExpectedUpdatedAt = createdDetail.ConcurrencyUpdatedAt,
                    CheckConcurrency = true,
                    ModelId = createCmd.ModelId,
                    CategoryId = createCmd.CategoryId,
                    DistrictId = createCmd.DistrictId,
                    TrimLevel = createCmd.TrimLevel,
                    ModelYear = createCmd.ModelYear,
                    Mileage = 13000,
                    FuelType = createCmd.FuelType,
                    Transmission = createCmd.Transmission,
                    BodyType = createCmd.BodyType,
                    Color = createCmd.Color,
                    VehicleCondition = createCmd.VehicleCondition,
                    EngineDisplacementCc = createCmd.EngineDisplacementCc,
                    EnginePowerHp = createCmd.EnginePowerHp,
                    DriveType = createCmd.DriveType,
                    HasHeavyDamageRecord = createCmd.HasHeavyDamageRecord,
                    Title = createCmd.Title + " (Güncel)",
                    Description = createCmd.Description,
                    Price = 975000m,
                    IsExchangeAvailable = true,
                    HasWarranty = true,
                    ReplaceImages = false
                };

                DateTimeOffset firstUpdatedAt = listingRepo.UpdateListingAsync(testActorUserId, upd1).GetAwaiter().GetResult();

                // Eski (NULL) updated_at ile 40001 concurrency çakışması testi
                bool conflictCaught = false;
                try
                {
                    listingRepo.UpdateListingAsync(testActorUserId, upd1).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx)
                {
                    conflictCaught = pgEx.SqlState == "40001";
                }
                if (!conflictCaught)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> SQLSTATE 40001 optimistic concurrency çakışması yakalanmadı.");
                    return 1;
                }

                // Güncel updated_at ile fotoğraf değiştirme (p_replace_images = TRUE)
                upd1.ExpectedUpdatedAt = firstUpdatedAt;
                upd1.ReplaceImages = true;
                upd1.ImageData = new[] { validPng };
                upd1.ImageFileNames = new[] { "smoke_replaced_cover.png" };
                upd1.ImageMimeTypes = new[] { ListingImageValidator.MimePng };
                upd1.ImageDisplayOrders = new short[] { 1 };
                DateTimeOffset secondUpdatedAt = listingRepo.UpdateListingAsync(testActorUserId, upd1).GetAwaiter().GetResult();
                if (secondUpdatedAt <= firstUpdatedAt)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Güncel updated_at ilerlemedi.");
                    return 1;
                }

                Console.WriteLine("[LISTING-WRITE] Phase B Update & 40001 : PASS (NULL->TS1->40001->ReplaceImages->TS2)");

                // Başka kullanıcı (user_id=2) ile yetkisiz düzenleme/durum/silme reddi (42501)
                bool unauthStatus = false;
                bool unauthDelete = false;
                try { listingRepo.ChangeListingStatusAsync(otherUserId, committedListingId, ListingStatus.Inactive).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { unauthStatus = pgEx.SqlState == "42501"; }
                try { listingRepo.DeleteListingAsync(otherUserId, committedListingId).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { unauthDelete = pgEx.SqlState == "42501"; }
                if (!unauthStatus || !unauthDelete)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Başka kullanıcı müdahalesi 42501 ile reddedilmedi.");
                    return 1;
                }

                // Active -> Inactive: ana sayfadan gizlenmeli, sahip detayında görünmeli
                listingRepo.ChangeListingStatusAsync(testActorUserId, committedListingId, ListingStatus.Inactive).GetAwaiter().GetResult();
                ListingDetailModel publicWhenInactive = listingRepo.GetVisibleListingDetailByIdAsync(committedListingId).GetAwaiter().GetResult();
                ListingDetailModel ownerWhenInactive = listingRepo.GetOwnerListingDetailByIdAsync(testActorUserId, committedListingId).GetAwaiter().GetResult();
                if (publicWhenInactive != null || ownerWhenInactive == null)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Pasif ilan görünürlük/sahiplik ayrımı başarısız.");
                    return 1;
                }

                Console.WriteLine("[LISTING-WRITE] Phase B Auth & Owner   : PASS (42501 + Inactive Owner Access)");

                // Kontrollü silme (cleanup)
                listingRepo.DeleteListingAsync(testActorUserId, committedListingId).GetAwaiter().GetResult();
                int deletedId = committedListingId;
                committedListingId = 0;

                ListingDetailModel afterDelete = listingRepo.GetOwnerListingDetailByIdAsync(testActorUserId, deletedId).GetAwaiter().GetResult();
                if (afterDelete != null)
                {
                    Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> Silinen ilan hâlâ okunabiliyor.");
                    return 1;
                }

                Console.WriteLine("[LISTING-WRITE] Phase B Delete Cleanup : PASS (listing_id=" + deletedId + " temizlendi)");
                Console.WriteLine("[LISTING-WRITE] Sequence Note          : Identity sequence değerleri rollback/delete ile geri sarılmaz (PostgreSQL standardı).");
                Console.WriteLine("LISTING WRITE SMOKE TEST: PASS");
                return 0;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("LISTING WRITE SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (committedListingId > 0 && container != null)
                {
                    try
                    {
                        container.ListingRepository.DeleteListingAsync(testActorUserId, committedListingId).GetAwaiter().GetResult();
                        Console.WriteLine("[LISTING-WRITE] Failsafe Cleanup       : Geçici listing_id=" + committedListingId + " temizlendi.");
                    }
                    catch
                    {
                        Console.Error.WriteLine("[LISTING-WRITE] Failsafe Cleanup WARN  : Geçici listing_id=" + committedListingId + " otomatik temizlenemedi.");
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[LISTING-WRITE] Resource Disposal      : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunFavoriteSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Yazma testi varsayılan olarak kapalıdır. Kontrollü geçici fixture ile çalıştırmak için --allow-write argümanını verin.");
                Console.Error.Flush();
                return 1;
            }

            AppServiceContainer container = null;
            int tempListingId = 0;
            int userAId = 0;
            int userBId = 0;

            try
            {
                container = AppServiceContainer.CreateFromEnvironment();
                DbSmokeTestResult baseCheck = container.ConnectionFactory.RunSmokeTestAsync().GetAwaiter().GetResult();
                if (!string.Equals(baseCheck.DatabaseName, "gaziden_db", StringComparison.Ordinal) ||
                    !string.Equals(baseCheck.CurrentUser, "gaziden_app", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Beklenen veritabanı/rol (gaziden_db / gaziden_app) eşleşmiyor.");
                    return 1;
                }

                Console.WriteLine("[FAVORITE-SMOKE] Database / Role        : " + baseCheck.DatabaseName + " / " + baseCheck.CurrentUser);

                // İki aktif standart kullanıcıyı canlı veritabanından salt okunur bul
                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                using (NpgsqlCommand userCmd = container.ConnectionFactory.CreateCommand(
                    conn,
                    "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 2;"))
                using (NpgsqlDataReader reader = userCmd.ExecuteReaderAsync().GetAwaiter().GetResult())
                {
                    if (reader.Read()) userAId = reader.GetInt32(0);
                    if (reader.Read()) userBId = reader.GetInt32(0);
                }

                if (userAId <= 0 || userBId <= 0 || userAId == userBId)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Test için iki farklı aktif standart kullanıcı bulunamadı.");
                    return 1;
                }

                CatalogRepository catalogRepo = container.CatalogRepository;
                ListingRepository listingRepo = container.ListingRepository;
                FavoriteRepository favoriteRepo = container.FavoriteRepository;

                List<VehicleCategoryModel> cats = catalogRepo.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                List<VehicleBrandModel> brands = catalogRepo.GetActiveBrandsAsync(true).GetAwaiter().GetResult();
                List<VehicleModelEntry> models = brands.Count > 0
                    ? catalogRepo.GetActiveModelsByBrandIdAsync(brands[0].Id).GetAwaiter().GetResult()
                    : new List<VehicleModelEntry>();
                List<CityModel> cities = catalogRepo.GetCitiesAsync().GetAwaiter().GetResult();
                List<DistrictModel> districts = cities.Count > 0
                    ? catalogRepo.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult()
                    : new List<DistrictModel>();

                if (cats.Count == 0 || models.Count == 0 || districts.Count == 0)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Aktif kategori/model/ilçe bulunamadı.");
                    return 1;
                }

                byte[] validPng = Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+ip1sAAAAASUVORK5CYII=");

                CreateListingDbCommand createCmd = new CreateListingDbCommand
                {
                    ModelId = models[0].Id,
                    CategoryId = cats[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "Favori Smoke Test",
                    ModelYear = (short)DateTime.Today.Year,
                    Mileage = 15000,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1500,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Gaziden Faz 6.4.5 Favori Smoke Test İlanı",
                    Description = "Bu geçici ilan Faz 6.4.5 favori smoke testi için oluşturulmuş olup test sonunda cascade ile temizlenecektir.",
                    Price = 980000m,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    ImageData = new[] { validPng },
                    ImageFileNames = new[] { "fav_smoke_cover.png" },
                    ImageMimeTypes = new[] { ListingImageValidator.MimePng },
                    ImageDisplayOrders = new short[] { 1 }
                };

                CreateListingDbResult created = listingRepo.CreateListingAsync(userAId, createCmd).GetAwaiter().GetResult();
                tempListingId = created.ListingId;
                Console.WriteLine("[FAVORITE-SMOKE] Temp Fixture Created   : listing_id=" + tempListingId + " (owner=" + userAId + ", otherUser=" + userBId + ")");

                // 1. Favori ekleme
                FavoriteWriteDbResult add1 = favoriteRepo.AddFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (add1.AddOutcome != FavoriteAddOutcome.Added || !add1.IsFavorite || !add1.WasChanged)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 1 (Favori ekleme) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 1. Add Favorite        : PASS");

                // 2. Mükerrer favori eklenmesinin engellenmesi (ON CONFLICT DO NOTHING ayrımı)
                FavoriteWriteDbResult add2 = favoriteRepo.AddFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (add2.AddOutcome != FavoriteAddOutcome.AlreadyExists || !add2.IsFavorite || add2.WasChanged)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 2 (Mükerrer favori koruması) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 2. Duplicate Guard     : PASS (AlreadyExists, WasChanged=False)");

                // 3. Tekil ve toplu favori okuma + görünür kapak erişimi
                bool isFavSingle = favoriteRepo.IsFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                HashSet<int> favBatch = favoriteRepo.GetFavoriteListingIdsAsync(userAId, new[] { tempListingId }).GetAwaiter().GetResult();
                List<FavoriteListingItemModel> favListA = favoriteRepo.GetUserFavoriteListingsAsync(userAId).GetAwaiter().GetResult();
                Dictionary<int, ListingBinaryImage> visibleCovers = favoriteRepo.GetFavoriteCoverImagesByListingIdsAsync(userAId, new[] { tempListingId }).GetAwaiter().GetResult();
                FavoriteListingItemModel tempItemA = null;
                for (int i = 0; i < favListA.Count; i++)
                {
                    if (favListA[i].Listing != null && favListA[i].Listing.Id == tempListingId)
                    {
                        tempItemA = favListA[i];
                        break;
                    }
                }
                if (!isFavSingle || !favBatch.Contains(tempListingId) || tempItemA == null ||
                    tempItemA.DisplayCategory != FavoriteDisplayCategory.Active || !tempItemA.CanOpenDetail ||
                    !visibleCovers.ContainsKey(tempListingId))
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 3 (Tekil/toplu okuma ve görünür kapak) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 3. Single & Batch Read : PASS");

                // 4. Kullanıcı bazlı favori izolasyonu
                bool isFavOther = favoriteRepo.IsFavoriteAsync(userBId, tempListingId).GetAwaiter().GetResult();
                HashSet<int> otherBatch = favoriteRepo.GetFavoriteListingIdsAsync(userBId, new[] { tempListingId }).GetAwaiter().GetResult();
                List<FavoriteListingItemModel> favListB = favoriteRepo.GetUserFavoriteListingsAsync(userBId).GetAwaiter().GetResult();
                bool leakedToOther = false;
                for (int i = 0; i < favListB.Count; i++)
                {
                    if (favListB[i].Listing != null && favListB[i].Listing.Id == tempListingId)
                    {
                        leakedToOther = true;
                        break;
                    }
                }
                if (isFavOther || otherBatch.Contains(tempListingId) || leakedToOther)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 4 (Kullanıcı izolasyonu) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 4. User Isolation      : PASS");

                // 5. Favori kaldırma
                FavoriteWriteDbResult rem1 = favoriteRepo.RemoveFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                bool afterRem = favoriteRepo.IsFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (rem1.RemoveOutcome != FavoriteRemoveOutcome.Removed || rem1.IsFavorite || !rem1.WasChanged || afterRem)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 5 (Favori kaldırma) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 5. Remove Favorite     : PASS");

                // 6. Tekrarlanan kaldırma işlemi (idempotent)
                FavoriteWriteDbResult rem2 = favoriteRepo.RemoveFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (rem2.RemoveOutcome != FavoriteRemoveOutcome.AlreadyAbsent || rem2.IsFavorite || rem2.WasChanged)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 6 (Tekrarlanan kaldırma idempotency) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 6. Idempotent Remove   : PASS (AlreadyAbsent)");

                // Senaryo 7 & 8 hazırlık: userA favoriye ekler, ardından ilan pasifleştirilir
                FavoriteWriteDbResult reAdd = favoriteRepo.AddFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (reAdd.AddOutcome != FavoriteAddOutcome.Added)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Pasifleştirme öncesi favori eklenemedi.");
                    return 1;
                }

                listingRepo.ChangeListingStatusAsync(userAId, tempListingId, ListingStatus.Inactive).GetAwaiter().GetResult();

                // 7. Görünür olmayan ilana yeni favori ekleme engeli
                FavoriteWriteDbResult addHidden = favoriteRepo.AddFavoriteAsync(userBId, tempListingId).GetAwaiter().GetResult();
                if (addHidden.AddOutcome != FavoriteAddOutcome.ListingNotVisible || addHidden.IsFavorite || addHidden.WasChanged)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 7 (Görünür olmayan ilana favori engeli) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 7. Hidden Add Blocked  : PASS (ListingNotVisible)");

                // 8. Sonradan pasifleştirilen ilanın mevcut favori ilişkisinin korunması ve kapak gizliliği
                List<FavoriteListingItemModel> favAfterInactive = favoriteRepo.GetUserFavoriteListingsAsync(userAId).GetAwaiter().GetResult();
                Dictionary<int, ListingBinaryImage> hiddenCovers = favoriteRepo.GetFavoriteCoverImagesByListingIdsAsync(userAId, new[] { tempListingId }).GetAwaiter().GetResult();
                FavoriteListingItemModel hiddenItem = null;
                for (int i = 0; i < favAfterInactive.Count; i++)
                {
                    if (favAfterInactive[i].Listing != null && favAfterInactive[i].Listing.Id == tempListingId)
                    {
                        hiddenItem = favAfterInactive[i];
                        break;
                    }
                }
                if (hiddenItem == null || hiddenItem.DisplayCategory != FavoriteDisplayCategory.Unavailable ||
                    hiddenItem.CanOpenDetail || hiddenCovers.ContainsKey(tempListingId))
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 8 (Pasifleştirilen favori koruması / görsel gizliliği) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 8. Passive Preserved   : PASS (Unavailable, CanOpenDetail=False, CoverHidden)");

                // 9. Görünür olmayan favorinin kaldırılması
                FavoriteWriteDbResult remHidden = favoriteRepo.RemoveFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                if (remHidden.RemoveOutcome != FavoriteRemoveOutcome.Removed || remHidden.IsFavorite || !remHidden.WasChanged)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 9 (Görünür olmayan favori kaldırma) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 9. Remove Non-Visible  : PASS");

                // 10. İlan silindiğinde favorilerin ON DELETE CASCADE ile temizlenmesi
                listingRepo.ChangeListingStatusAsync(userAId, tempListingId, ListingStatus.Active).GetAwaiter().GetResult();
                favoriteRepo.AddFavoriteAsync(userAId, tempListingId).GetAwaiter().GetResult();
                favoriteRepo.AddFavoriteAsync(userBId, tempListingId).GetAwaiter().GetResult();

                int cascadeListingId = tempListingId;
                listingRepo.DeleteListingAsync(userAId, cascadeListingId).GetAwaiter().GetResult();
                tempListingId = 0;

                bool afterCascadeA = favoriteRepo.IsFavoriteAsync(userAId, cascadeListingId).GetAwaiter().GetResult();
                bool afterCascadeB = favoriteRepo.IsFavoriteAsync(userBId, cascadeListingId).GetAwaiter().GetResult();
                if (afterCascadeA || afterCascadeB)
                {
                    Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> Senaryo 10 (ON DELETE CASCADE) başarısız.");
                    return 1;
                }
                Console.WriteLine("[FAVORITE-SMOKE] 10. Cascade Cleanup    : PASS (listing_id=" + cascadeListingId + " ve favorileri temizlendi)");
                Console.WriteLine("[FAVORITE-SMOKE] Sequence Note          : Identity sequence değerleri delete ile geri sarılmaz (PostgreSQL standardı).");
                Console.WriteLine("FAVORITE SMOKE TEST: PASS");
                return 0;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("FAVORITE SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (tempListingId > 0 && container != null && userAId > 0)
                {
                    try
                    {
                        container.ListingRepository.DeleteListingAsync(userAId, tempListingId).GetAwaiter().GetResult();
                        Console.WriteLine("[FAVORITE-SMOKE] Failsafe Cleanup       : Geçici listing_id=" + tempListingId + " temizlendi.");
                    }
                    catch
                    {
                        Console.Error.WriteLine("[FAVORITE-SMOKE] Failsafe Cleanup WARN  : Geçici listing_id=" + tempListingId + " otomatik temizlenemedi.");
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[FAVORITE-SMOKE] Resource Disposal      : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunProfileSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Yazma testi varsayılan olarak kapalıdır. Kontrollü geçici kullanıcı fixture'ı ile çalıştırmak için --allow-write argümanını verin.");
                Console.Error.Flush();
                return 1;
            }

            AppServiceContainer container = null;
            int tempUserId = 0;

            try
            {
                container = AppServiceContainer.CreateFromEnvironment();
                DbSmokeTestResult baseCheck = container.ConnectionFactory.RunSmokeTestAsync().GetAwaiter().GetResult();
                if (!string.Equals(baseCheck.DatabaseName, "gaziden_db", StringComparison.Ordinal) ||
                    !string.Equals(baseCheck.CurrentUser, "gaziden_app", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Beklenen veritabanı/rol (gaziden_db / gaziden_app) eşleşmiyor.");
                    return 1;
                }

                Console.WriteLine("[PROFILE-SMOKE] Database / Role         : " + baseCheck.DatabaseName + " / " + baseCheck.CurrentUser);

                string token = Guid.NewGuid().ToString("N").Substring(0, 12);
                string initialEmail = "profile.smoke." + token + "@gaziden.test";
                string updatedEmail = "profile.smoke.upd." + token + "@gaziden.test";
                // Çalışma zamanı geçici test parolaları (stdout/stderr'a kesinlikle yazılmaz)
                string initialPwd = "GzSmoke!" + token.Substring(0, 6) + "A1";
                string newPwd = "GzSmoke!" + token.Substring(6, 6) + "B2";
                string wrongPwd = "GzWrong!" + token.Substring(0, 6) + "X9";

                // Geçici standart kullanıcıyı gerçek AuthService.RegisterAsync üzerinden oluştur
                Models.Auth.RegisterRequest regReq = new Models.Auth.RegisterRequest
                {
                    FirstName = "Profil",
                    LastName = "Test",
                    Email = initialEmail,
                    Phone = "05321112233",
                    Password = initialPwd,
                    ConfirmPassword = initialPwd
                };

                Models.Auth.RegisterResult regRes = container.AuthService.RegisterAsync(regReq).GetAwaiter().GetResult();
                if (regRes == null || !regRes.IsSuccess || regRes.UserId <= 0)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Geçici kullanıcı oluşturulamadı.");
                    return 1;
                }

                tempUserId = regRes.UserId;
                Console.WriteLine("[PROFILE-SMOKE] Temp Fixture Created    : user_id=" + tempUserId);

                // Gerçek LoginAsync akışıyla oturum aç (sahte SessionContext kullanılmaz)
                Models.Auth.LoginResult login1 = container.AuthService.LoginAsync(initialEmail, initialPwd).GetAwaiter().GetResult();
                if (login1 == null || !login1.IsSuccess || login1.Session == null || login1.Session.UserId != tempUserId)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Geçici kullanıcı ile gerçek LoginAsync başarısız.");
                    return 1;
                }

                Guid originalSessionId = login1.Session.SessionId;
                DateTime originalAuthUtc = login1.Session.AuthenticatedAtUtc;
                Console.WriteLine("[PROFILE-SMOKE] Real Auth Login         : PASS (AuthService.LoginAsync)");

                // 1 & 2. Profil ve istatistik okuma (ProfileService -> ProfileRepository + vw_user_listing_statistics)
                ProfileLoadResult loadRes = container.ProfileService.GetCurrentProfileAsync().GetAwaiter().GetResult();
                if (loadRes == null || !loadRes.IsSuccess || loadRes.Profile == null || loadRes.Statistics == null ||
                    loadRes.Profile.UserId != tempUserId ||
                    loadRes.Profile.Role != UserRole.User ||
                    loadRes.Profile.Status != UserStatus.Active ||
                    loadRes.Statistics.TotalListings != 0 ||
                    loadRes.Statistics.FavoriteCount != 0)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 1-2 (Profil ve istatistik okuma) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 1. Profile Read         : PASS (ProfileService + ProfileRepository)");
                Console.WriteLine("[PROFILE-SMOKE] 2. Statistics Read      : PASS (vw_user_listing_statistics)");

                // 3. Ad, soyad ve telefon güncelleme + SessionManager senkronizasyonu
                ProfileUpdateResult updNamePhone = container.ProfileService.UpdateCurrentProfileAsync(new ProfileUpdateRequest
                {
                    FirstName = "Güncel",
                    LastName = "Kullanıcı",
                    Email = initialEmail,
                    Phone = "05334445566"
                }).GetAwaiter().GetResult();

                SessionContext afterUpd1 = container.SessionManager.CurrentSession;
                if (updNamePhone == null || !updNamePhone.IsSuccess || updNamePhone.UpdatedProfile == null ||
                    !string.Equals(updNamePhone.UpdatedProfile.FirstName, "Güncel", StringComparison.Ordinal) ||
                    !string.Equals(updNamePhone.UpdatedProfile.LastName, "Kullanıcı", StringComparison.Ordinal) ||
                    !string.Equals(updNamePhone.UpdatedProfile.Phone, "0533 444 55 66", StringComparison.Ordinal) ||
                    afterUpd1 == null ||
                    afterUpd1.SessionId != originalSessionId ||
                    afterUpd1.UserId != tempUserId ||
                    afterUpd1.Role != UserRole.User ||
                    afterUpd1.AuthenticatedAtUtc != originalAuthUtc ||
                    !string.Equals(afterUpd1.FullName, "Güncel Kullanıcı", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 3 (Ad/soyad/telefon güncelleme ve Session senkronizasyonu) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 3. Name/Phone & Session : PASS (SessionId/AuthUtc korundu)");

                // 4. E-posta güncelleme
                ProfileUpdateResult updEmailRes = container.ProfileService.UpdateCurrentProfileAsync(new ProfileUpdateRequest
                {
                    FirstName = "Güncel",
                    LastName = "Kullanıcı",
                    Email = updatedEmail,
                    Phone = "0533 444 55 66"
                }).GetAwaiter().GetResult();

                SessionContext afterUpd2 = container.SessionManager.CurrentSession;
                if (updEmailRes == null || !updEmailRes.IsSuccess || updEmailRes.UpdatedProfile == null ||
                    !string.Equals(updEmailRes.UpdatedProfile.Email, updatedEmail, StringComparison.Ordinal) ||
                    !updEmailRes.UpdatedProfile.UpdatedAt.HasValue ||
                    afterUpd2 == null ||
                    afterUpd2.SessionId != originalSessionId ||
                    !string.Equals(afterUpd2.Email, updatedEmail, StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 4 (E-posta güncelleme) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 4. Email Update         : PASS (updated_at trigger + Session sync)");

                // 5. Mükerrer e-posta reddi (SQLSTATE 23505)
                string existingOtherEmail = null;
                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                using (NpgsqlCommand cmd = container.ConnectionFactory.CreateCommand(
                    conn,
                    "SELECT email FROM public.users WHERE user_id <> @uid ORDER BY user_id ASC LIMIT 1;"))
                {
                    cmd.Parameters.Add("@uid", NpgsqlTypes.NpgsqlDbType.Integer).Value = tempUserId;
                    object scalar = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                    if (scalar != null && scalar != DBNull.Value)
                    {
                        existingOtherEmail = Convert.ToString(scalar);
                    }
                }

                if (string.IsNullOrWhiteSpace(existingOtherEmail))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Mükerrer e-posta testi için mevcut başka kullanıcı bulunamadı.");
                    return 1;
                }

                ProfileUpdateResult dupEmailRes = container.ProfileService.UpdateCurrentProfileAsync(new ProfileUpdateRequest
                {
                    FirstName = "Güncel",
                    LastName = "Kullanıcı",
                    Email = existingOtherEmail,
                    Phone = "0533 444 55 66"
                }).GetAwaiter().GetResult();

                if (dupEmailRes == null || dupEmailRes.IsSuccess ||
                    container.SessionManager.CurrentSession == null ||
                    !string.Equals(container.SessionManager.CurrentSession.Email, updatedEmail, StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 5 (Mükerrer e-posta reddi) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 5. Duplicate Email 23505: PASS (Session değişmedi)");

                // 6. Rol ve hesap durumunun korunması (Repository seviyesi)
                UserProfileModel repoCheck = container.ProfileRepository.GetUserProfileAsync(tempUserId).GetAwaiter().GetResult();
                if (repoCheck == null || repoCheck.Role != UserRole.User || repoCheck.Status != UserStatus.Active)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 6 (Rol ve durum koruması) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 6. Role/Status Guard    : PASS (Repository: User / Active)");

                // Eski password_hash'i yalnızca bellek içinde yakala (asla loglama) — Senaryo 11 CAS testi için
                Models.Auth.AuthUserRecord oldPwdState = container.AuthRepository.GetPasswordStateByUserIdAsync(tempUserId).GetAwaiter().GetResult();
                if (oldPwdState == null || string.IsNullOrWhiteSpace(oldPwdState.PasswordHash))
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Mevcut parola durumu okunamadı.");
                    return 1;
                }
                string staleOldHash = oldPwdState.PasswordHash;

                // 7. Yanlış mevcut parola ile parola değiştirme reddi (Gerçek AuthService)
                ProfilePasswordChangeResult wrongPwdRes = container.ProfileService
                    .ChangeCurrentPasswordAsync(wrongPwd, newPwd, newPwd)
                    .GetAwaiter()
                    .GetResult();
                if (wrongPwdRes == null || wrongPwdRes.IsSuccess || wrongPwdRes.SessionInvalidated)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 7 (Yanlış mevcut parola reddi) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 7. Wrong Current Pwd    : PASS (AuthService reddi)");

                // 8. Geçerli parola değiştirme (Gerçek AuthService + PBKDF2-SHA256 600k)
                ProfilePasswordChangeResult validPwdRes = container.ProfileService
                    .ChangeCurrentPasswordAsync(initialPwd, newPwd, newPwd)
                    .GetAwaiter()
                    .GetResult();
                if (validPwdRes == null || !validPwdRes.IsSuccess ||
                    container.SessionManager.CurrentSession == null ||
                    container.SessionManager.CurrentSession.SessionId != originalSessionId)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 8 (Geçerli parola değiştirme) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 8. Valid Password Change: PASS (AuthService + aktif oturum korundu)");

                // 9. Eski parolanın artık doğrulanmaması (Gerçek Logout + LoginAsync)
                container.AuthService.Logout();
                Models.Auth.LoginResult oldPwdLogin = container.AuthService.LoginAsync(updatedEmail, initialPwd).GetAwaiter().GetResult();
                if (oldPwdLogin != null && oldPwdLogin.IsSuccess)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 9 (Eski parola hâlâ doğrulanıyor).");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 9. Old Password Rejected: PASS (AuthService.LoginAsync)");

                // 10. Yeni e-posta ve yeni parolanın doğrulanması (Gerçek LoginAsync)
                Models.Auth.LoginResult newPwdLogin = container.AuthService.LoginAsync(updatedEmail, newPwd).GetAwaiter().GetResult();
                if (newPwdLogin == null || !newPwdLogin.IsSuccess || newPwdLogin.Session == null || newPwdLogin.Session.UserId != tempUserId)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 10 (Yeni e-posta/parola girişi) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 10. New Email/Pwd Login : PASS (AuthService.LoginAsync)");

                // 11. Eski password_hash üzerinden atomik CAS güncellemesinin reddi (Repository seviyesi)
                string anotherHash = container.PasswordHasher.HashPassword("GzExtra!" + token.Substring(0, 6) + "C3");
                bool staleCasUpdated = container.AuthRepository
                    .UpdatePasswordHashAtomicAsync(tempUserId, staleOldHash, anotherHash)
                    .GetAwaiter()
                    .GetResult();
                if (staleCasUpdated)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 11 (Eski password_hash CAS reddi) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 11. Stale Hash CAS Guard: PASS (AuthRepository: 0 satır)");

                // 12. Geçici kullanıcı hesabının güvenli biçimde temizlenmesi
                container.AuthService.Logout();
                int cleanedUserId = tempUserId;
                int deletedRows = DeleteTempSmokeUser(container.ConnectionFactory, cleanedUserId);
                tempUserId = 0;

                UserProfileModel afterDelete = container.ProfileRepository.GetUserProfileAsync(cleanedUserId).GetAwaiter().GetResult();
                if (deletedRows != 1 || afterDelete != null)
                {
                    Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> Senaryo 12 (Geçici hesap temizliği) başarısız.");
                    return 1;
                }
                Console.WriteLine("[PROFILE-SMOKE] 12. Temp User Cleanup   : PASS (user_id=" + cleanedUserId + " temizlendi)");
                Console.WriteLine("[PROFILE-SMOKE] Sequence Note           : Identity sequence değerleri delete ile geri sarılmaz (PostgreSQL standardı).");
                Console.WriteLine("PROFILE SMOKE TEST: PASS");
                return 0;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("PROFILE SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (tempUserId > 0 && container != null)
                {
                    try
                    {
                        DeleteTempSmokeUser(container.ConnectionFactory, tempUserId);
                        Console.WriteLine("[PROFILE-SMOKE] Failsafe Cleanup        : Geçici user_id=" + tempUserId + " temizlendi.");
                    }
                    catch
                    {
                        Console.Error.WriteLine("[PROFILE-SMOKE] Failsafe Cleanup WARN   : Geçici user_id=" + tempUserId + " otomatik temizlenemedi.");
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[PROFILE-SMOKE] Resource Disposal       : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int DeleteTempSmokeUser(DbConnectionFactory factory, int userId)
        {
            const string sql = "DELETE FROM public.users WHERE user_id = @user_id AND role = 'User';";
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            using (NpgsqlCommand cmd = factory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = userId;
                return cmd.ExecuteNonQueryAsync().GetAwaiter().GetResult();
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
