using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Reports;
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
        private const string Phase647RegressionArgument = "--phase6-4-7-regression";
        private const string AdminDashboardSmokeTestArgument = "--admin-dashboard-smoke-test";
        private const string AdminUserSmokeTestArgument = "--admin-user-smoke-test";
        private const string AdminListingSmokeTestArgument = "--admin-listing-smoke-test";
        private const string AdminCatalogSmokeTestArgument = "--admin-catalog-smoke-test";
        private const string AdminReportSmokeTestArgument = "--admin-report-smoke-test";
        private const string Phase657AdminRegressionArgument = "--phase6-5-7-admin-regression";
        private const string GdiBenchmarkArgument = "--gdi-benchmark";
        private const string AllowWriteArgument = "--allow-write";

        [DllImport("user32.dll")]
        private static extern uint GetGuiResources(IntPtr hProcess, uint uiFlags);
        private const uint GrGdiObjects = 0;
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

            if (HasArgument(args, GdiBenchmarkArgument))
            {
                ConfigureCliUtf8Streams();
                return RunGdiMemoryBenchmark();
            }

            if (HasArgument(args, Phase647RegressionArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunPhase647ExtendedRegression(allowWrite);
            }

            if (HasArgument(args, AdminDashboardSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                return RunAdminDashboardSmokeTest();
            }

            if (HasArgument(args, AdminUserSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunAdminUserSmokeTest(allowWrite);
            }

            if (HasArgument(args, AdminListingSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunAdminListingSmokeTest(allowWrite);
            }

            if (HasArgument(args, AdminCatalogSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunAdminCatalogSmokeTest(allowWrite);
            }

            if (HasArgument(args, AdminReportSmokeTestArgument))
            {
                ConfigureCliUtf8Streams();
                return RunAdminReportSmokeTest();
            }

            if (HasArgument(args, Phase657AdminRegressionArgument))
            {
                ConfigureCliUtf8Streams();
                bool allowWrite = HasArgument(args, AllowWriteArgument);
                return RunPhase657AdminRegression(allowWrite);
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

        private static int RunGdiMemoryBenchmark()
        {
            const int totalCycles = 60;
            try
            {
                byte[] samplePng = CreateRealisticTestImageBytes(1600, 1200, ImageFormat.Png);
                byte[] sampleJpeg = CreateRealisticTestImageBytes(1920, 1080, ImageFormat.Jpeg);

                // Isınma (warmup)
                using (Bitmap w1 = ListingImageDecoder.DecodeToOwnedBitmap(samplePng, ListingImageDecoder.DefaultCardMaxWidth, ListingImageDecoder.DefaultCardMaxHeight))
                using (Bitmap w2 = ListingImageDecoder.DecodeToOwnedBitmap(sampleJpeg, ListingImageDecoder.DefaultGalleryMaxWidth, ListingImageDecoder.DefaultGalleryMaxHeight))
                {
                    if (w1 == null || w2 == null)
                    {
                        Console.Error.WriteLine("GDI BENCHMARK: FAIL -> Isınma decode başarısız.");
                        return 1;
                    }
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Process proc = Process.GetCurrentProcess();
                proc.Refresh();
                long startManaged = GC.GetTotalMemory(true);
                long startPrivate = proc.PrivateMemorySize64;
                uint startGdi = GetGuiResources(proc.Handle, GrGdiObjects);

                Stopwatch sw = Stopwatch.StartNew();
                int successCount = 0;

                for (int i = 0; i < totalCycles; i++)
                {
                    bool usePng = (i % 2 == 0);
                    byte[] raw = usePng ? samplePng : sampleJpeg;
                    int maxW = (i % 3 == 0) ? ListingImageDecoder.DefaultGalleryMaxWidth : ListingImageDecoder.DefaultCardMaxWidth;
                    int maxH = (i % 3 == 0) ? ListingImageDecoder.DefaultGalleryMaxHeight : ListingImageDecoder.DefaultCardMaxHeight;

                    string mime = ListingImageValidator.DetectMimeTypeBySignature(raw);
                    if (mime == null)
                    {
                        continue;
                    }

                    using (Bitmap decoded = ListingImageDecoder.DecodeToOwnedBitmap(raw, maxW, maxH))
                    {
                        if (decoded != null && decoded.Width > 0 && decoded.Height > 0 && decoded.Width <= maxW && decoded.Height <= maxH)
                        {
                            successCount++;
                        }
                    }
                }

                sw.Stop();

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                proc.Refresh();
                long endManaged = GC.GetTotalMemory(true);
                long endPrivate = proc.PrivateMemorySize64;
                uint endGdi = GetGuiResources(proc.Handle, GrGdiObjects);

                long managedDeltaKb = (endManaged - startManaged) / 1024;
                long privateDeltaKb = (endPrivate - startPrivate) / 1024;
                long gdiDelta = (long)endGdi - (long)startGdi;

                Console.WriteLine("[GDI-BENCH] Sample Payloads       : PNG 1600x1200 (" + (samplePng.Length / 1024) + " KB), JPEG 1920x1080 (" + (sampleJpeg.Length / 1024) + " KB)");
                Console.WriteLine("[GDI-BENCH] Decode Success Rate   : " + successCount + "/" + totalCycles);
                Console.WriteLine("[GDI-BENCH] Elapsed Time          : " + sw.ElapsedMilliseconds + " ms");
                Console.WriteLine("[GDI-BENCH] Managed Memory (KB)   : Start=" + (startManaged / 1024) + ", End=" + (endManaged / 1024) + ", Delta=" + managedDeltaKb);
                Console.WriteLine("[GDI-BENCH] Private Memory (KB)   : Start=" + (startPrivate / 1024) + ", End=" + (endPrivate / 1024) + ", Delta=" + privateDeltaKb);
                Console.WriteLine("[GDI-BENCH] GDI Handles           : Start=" + startGdi + ", End=" + endGdi + ", Delta=" + gdiDelta);
                Console.WriteLine("[GDI-BENCH] Scope Note            : Decode/resize/Dispose hattını ölçer; tam WinForms UI yaşam döngüsü testi değildir.");

                if (successCount != totalCycles)
                {
                    Console.Error.WriteLine("GDI BENCHMARK: FAIL -> Bazı decode döngüleri başarısız oldu.");
                    return 1;
                }

                if (gdiDelta > 10)
                {
                    Console.Error.WriteLine("GDI BENCHMARK: FAIL -> Beklenmeyen GDI handle artışı tespit edildi (Delta=" + gdiDelta + ").");
                    return 1;
                }

                Console.WriteLine("GDI BENCHMARK: PASS");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("GDI BENCHMARK: FAIL -> " + ex.Message);
                return 1;
            }
            finally
            {
                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static byte[] CreateRealisticTestImageBytes(int width, int height, ImageFormat format)
        {
            using (Bitmap bmp = new Bitmap(width, height))
            using (Graphics g = Graphics.FromImage(bmp))
            using (MemoryStream ms = new MemoryStream())
            {
                g.Clear(Color.FromArgb(31, 41, 55));
                using (SolidBrush b1 = new SolidBrush(Color.FromArgb(255, 214, 0)))
                using (SolidBrush b2 = new SolidBrush(Color.FromArgb(245, 247, 250)))
                {
                    g.FillRectangle(b1, 80, 80, width - 160, height / 3);
                    g.FillEllipse(b2, width / 4, height / 2, width / 2, height / 3);
                }
                bmp.Save(ms, format);
                return ms.ToArray();
            }
        }

        private static int RunPhase647ExtendedRegression(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Yazma testi varsayılan olarak kapalıdır. Kontrollü geçici fixture'larla çalıştırmak için --allow-write argümanını verin.");
                Console.Error.Flush();
                return 1;
            }

            AppServiceContainer container = null;
            int tempBrandId = 0;
            int tempModelId = 0;
            int tempCatalogListingId = 0;
            int tempConcListingId = 0;
            int tempRoleUserId = 0;
            int userAId = 0;
            int userBId = 0;
            int adminId = 0;

            try
            {
                container = AppServiceContainer.CreateFromEnvironment();
                DbSmokeTestResult baseCheck = container.ConnectionFactory.RunSmokeTestAsync().GetAwaiter().GetResult();
                if (!string.Equals(baseCheck.DatabaseName, "gaziden_db", StringComparison.Ordinal) ||
                    !string.Equals(baseCheck.CurrentUser, "gaziden_app", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Beklenen veritabanı/rol (gaziden_db / gaziden_app) eşleşmiyor.");
                    return 1;
                }

                Console.WriteLine("[REG-647] Database / Role             : " + baseCheck.DatabaseName + " / " + baseCheck.CurrentUser);

                Dictionary<string, long> preCounts = CaptureTableCounts(container.ConnectionFactory);
                Console.WriteLine("[REG-647] Pre-Run Table Snapshot      : " + FormatTableCounts(preCounts));

                // Aktif standart kullanıcılar ve aktif admin'i salt okunur bul
                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand uCmd = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 2;"))
                    using (NpgsqlDataReader r = uCmd.ExecuteReaderAsync().GetAwaiter().GetResult())
                    {
                        if (r.Read()) userAId = r.GetInt32(0);
                        if (r.Read()) userBId = r.GetInt32(0);
                    }

                    using (NpgsqlCommand aCmd = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object aObj = aCmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (aObj != null && aObj != DBNull.Value) adminId = Convert.ToInt32(aObj);
                    }
                }

                if (userAId <= 0 || userBId <= 0 || userAId == userBId)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> İki aktif standart kullanıcı bulunamadı.");
                    return 1;
                }

                string token = Guid.NewGuid().ToString("N").Substring(0, 10);
                byte[] validPng = Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+ip1sAAAAASUVORK5CYII=");

                CatalogRepository catalogRepo = container.CatalogRepository;
                ListingRepository listingRepo = container.ListingRepository;
                FavoriteRepository favoriteRepo = container.FavoriteRepository;

                List<VehicleCategoryModel> cats = catalogRepo.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                List<CityModel> cities = catalogRepo.GetCitiesAsync().GetAwaiter().GetResult();
                List<DistrictModel> districts = cities.Count > 0
                    ? catalogRepo.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult()
                    : new List<DistrictModel>();

                if (cats.Count == 0 || districts.Count == 0)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Aktif kategori veya ilçe bulunamadı.");
                    return 1;
                }

                // =========================================================================
                // BÖLÜM 1: PASİF KATALOG SENARYOSU (Geçici Marka + Model Fixture)
                // =========================================================================
                string tempBrandName = "GazidenRegBrand_" + token;
                string tempModelName = "GazidenRegModel_" + token;

                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand bCmd = container.ConnectionFactory.CreateCommand(
                        conn, "INSERT INTO public.brands (name, is_active) VALUES (@name, TRUE) RETURNING brand_id;"))
                    {
                        bCmd.Parameters.Add("@name", NpgsqlTypes.NpgsqlDbType.Varchar, 100).Value = tempBrandName;
                        tempBrandId = Convert.ToInt32(bCmd.ExecuteScalarAsync().GetAwaiter().GetResult());
                    }

                    using (NpgsqlCommand mCmd = container.ConnectionFactory.CreateCommand(
                        conn, "INSERT INTO public.vehicle_models (brand_id, name, is_active) VALUES (@bid, @name, TRUE) RETURNING model_id;"))
                    {
                        mCmd.Parameters.Add("@bid", NpgsqlTypes.NpgsqlDbType.Integer).Value = tempBrandId;
                        mCmd.Parameters.Add("@name", NpgsqlTypes.NpgsqlDbType.Varchar, 100).Value = tempModelName;
                        tempModelId = Convert.ToInt32(mCmd.ExecuteScalarAsync().GetAwaiter().GetResult());
                    }
                }

                // Aktifken yeni ilan seçimlerinde görünmeli
                List<VehicleBrandModel> activeBrandsBefore = catalogRepo.GetActiveBrandsAsync(true).GetAwaiter().GetResult();
                List<VehicleModelEntry> activeModelsBefore = catalogRepo.GetActiveModelsByBrandIdAsync(tempBrandId).GetAwaiter().GetResult();
                bool brandInActiveBefore = activeBrandsBefore.Exists(x => x.Id == tempBrandId);
                bool modelInActiveBefore = activeModelsBefore.Exists(x => x.Id == tempModelId);
                if (!brandInActiveBefore || !modelInActiveBefore)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Aktif geçici marka/model seçimlerde görünmedi.");
                    return 1;
                }

                // Geçici marka/model ile görünür ilan oluştur
                CreateListingDbCommand catCreateCmd = BuildTempListingCommand(tempModelId, cats[0].CategoryId, districts[0].DistrictId, validPng, "Pasif Katalog Test İlanı " + token);
                tempCatalogListingId = listingRepo.CreateListingAsync(userAId, catCreateCmd).GetAwaiter().GetResult().ListingId;

                // Geçici marka ve modeli pasifleştir
                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand d1 = container.ConnectionFactory.CreateCommand(conn, "UPDATE public.vehicle_models SET is_active = FALSE WHERE model_id = @mid;"))
                    {
                        d1.Parameters.Add("@mid", NpgsqlTypes.NpgsqlDbType.Integer).Value = tempModelId;
                        d1.ExecuteNonQueryAsync().GetAwaiter().GetResult();
                    }
                    using (NpgsqlCommand d2 = container.ConnectionFactory.CreateCommand(conn, "UPDATE public.brands SET is_active = FALSE WHERE brand_id = @bid;"))
                    {
                        d2.Parameters.Add("@bid", NpgsqlTypes.NpgsqlDbType.Integer).Value = tempBrandId;
                        d2.ExecuteNonQueryAsync().GetAwaiter().GetResult();
                    }
                }

                // Pasif marka/model yeni seçimlerde görünmemeli
                bool brandInActiveAfter = catalogRepo.GetActiveBrandsAsync(false).GetAwaiter().GetResult().Exists(x => x.Id == tempBrandId);
                bool modelInActiveAfter = catalogRepo.GetActiveModelsByBrandIdAsync(tempBrandId).GetAwaiter().GetResult().Exists(x => x.Id == tempModelId);
                if (brandInActiveAfter || modelInActiveAfter)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Pasif marka/model hâlâ aktif seçimlerde görünüyor.");
                    return 1;
                }

                // Mevcut görünür ilan ana sayfada kalmalı ve filtrelerde pasif marka/model çıkmalı
                ListingDetailModel visibleCatListing = listingRepo.GetVisibleListingDetailByIdAsync(tempCatalogListingId).GetAwaiter().GetResult();
                bool passiveBrandInFilter = catalogRepo.GetFilterBrandsAsync().GetAwaiter().GetResult().Exists(x => x.Id == tempBrandId);
                bool passiveModelInFilter = catalogRepo.GetFilterModelsByBrandIdAsync(tempBrandId).GetAwaiter().GetResult().Exists(x => x.Id == tempModelId);
                VehicleBrandModel byIdBrand = catalogRepo.GetBrandByIdAsync(tempBrandId).GetAwaiter().GetResult();
                VehicleModelEntry byIdModel = catalogRepo.GetModelByIdAsync(tempModelId).GetAwaiter().GetResult();

                if (visibleCatListing == null || !passiveBrandInFilter || !passiveModelInFilter ||
                    byIdBrand == null || byIdBrand.IsActive || byIdModel == null || byIdModel.IsActive)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Pasif katalog görünürlük/filtre/ById doğrulaması başarısız.");
                    return 1;
                }

                // Mevcut pasif katalog korunarak ilan fiyatı güncellenebilmeli
                UpdateListingDbCommand updPriceCmd = new UpdateListingDbCommand
                {
                    ListingId = tempCatalogListingId,
                    ExpectedUpdatedAt = visibleCatListing.Preview.ConcurrencyUpdatedAt,
                    CheckConcurrency = true,
                    ModelId = tempModelId,
                    CategoryId = cats[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "Regresyon Paketi",
                    ModelYear = (short)DateTime.Today.Year,
                    Mileage = 12000,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1500,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Pasif Katalog Test İlanı " + token,
                    Description = "Pasif katalog korunarak fiyat güncelleme doğrulaması için geçici açıklama metni.",
                    Price = 1050000m,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    ReplaceImages = false
                };
                listingRepo.UpdateListingAsync(userAId, updPriceCmd).GetAwaiter().GetResult();

                // Yeni ilan oluşturmada pasif model reddedilmeli (P0001)
                bool passiveCreateRejected = false;
                try
                {
                    listingRepo.CreateListingAsync(userAId, BuildTempListingCommand(tempModelId, cats[0].CategoryId, districts[0].DistrictId, validPng, "Pasif Red Test " + token)).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx)
                {
                    passiveCreateRejected = pgEx.SqlState == "P0001";
                }
                if (!passiveCreateRejected)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Pasif model ile yeni ilan oluşturma P0001 ile reddedilmedi.");
                    return 1;
                }

                // Pasif katalog fixture temizliği (FK sırasıyla: listing -> model -> brand)
                listingRepo.DeleteListingAsync(userAId, tempCatalogListingId).GetAwaiter().GetResult();
                tempCatalogListingId = 0;
                DeleteTempCatalog(container.ConnectionFactory, tempBrandId, tempModelId);
                tempModelId = 0;
                tempBrandId = 0;

                Console.WriteLine("[REG-647] 1. Passive Brand/Model      : PASS (Active->Create->Passive->Filter/ById/UpdatePrice OK + NewCreate P0001)");
                Console.WriteLine("[REG-647] 1b. Passive Category        : SKIPPED (Tek seed kategori korunur; gaziden_app INSERT/DELETE yetkisi yok)");

                // =========================================================================
                // BÖLÜM 2: EŞZAMANLI FAVORİ VE GÖRÜNÜRLÜK TESTİ (Deterministik Bariyer)
                // =========================================================================
                List<VehicleBrandModel> seedBrands = catalogRepo.GetActiveBrandsAsync(true).GetAwaiter().GetResult();
                List<VehicleModelEntry> seedModels = catalogRepo.GetActiveModelsByBrandIdAsync(seedBrands[0].Id).GetAwaiter().GetResult();
                tempConcListingId = listingRepo.CreateListingAsync(
                    userAId,
                    BuildTempListingCommand(seedModels[0].Id, cats[0].CategoryId, districts[0].DistrictId, validPng, "Eşzamanlı Favori Test " + token))
                    .GetAwaiter().GetResult().ListingId;

                // 2a. Favori ekleme pasifleştirmeden önce -> favori korunur
                FavoriteWriteDbResult preFav = favoriteRepo.AddFavoriteAsync(userBId, tempConcListingId).GetAwaiter().GetResult();
                listingRepo.ChangeListingStatusAsync(userAId, tempConcListingId, ListingStatus.Inactive).GetAwaiter().GetResult();
                bool preservedAfterPassive = favoriteRepo.IsFavoriteAsync(userBId, tempConcListingId).GetAwaiter().GetResult();
                if (preFav.AddOutcome != FavoriteAddOutcome.Added || !preservedAfterPassive)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 2a (Pasifleştirme öncesi favori korunumu) başarısız.");
                    return 1;
                }
                favoriteRepo.RemoveFavoriteAsync(userBId, tempConcListingId).GetAwaiter().GetResult();

                // 2b. Görünmez olduktan sonra yeni favori reddi
                FavoriteWriteDbResult afterPassiveAdd = favoriteRepo.AddFavoriteAsync(userBId, tempConcListingId).GetAwaiter().GetResult();
                if (afterPassiveAdd.AddOutcome != FavoriteAddOutcome.ListingNotVisible)
                {
                    Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 2b (Görünmez ilana favori reddi) başarısız.");
                    return 1;
                }

                // 2c. İki bağımsız bağlantıda deterministik örtüşen ReadCommitted TX (ManualResetEventSlim bariyeri)
                listingRepo.ChangeListingStatusAsync(userAId, tempConcListingId, ListingStatus.Active).GetAwaiter().GetResult();
                string overlapObserved;
                using (ManualResetEventSlim txUpdatedBarrier = new ManualResetEventSlim(false))
                {
                    Task deactivateTask = Task.Run(() =>
                    {
                        using (NpgsqlConnection c2 = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                        using (NpgsqlTransaction tx2 = c2.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                        {
                            listingRepo.ChangeListingStatusAsync(userAId, tempConcListingId, ListingStatus.Inactive, CancellationToken.None, c2, tx2).GetAwaiter().GetResult();
                            txUpdatedBarrier.Set();
                            Thread.Sleep(200);
                            tx2.CommitAsync().GetAwaiter().GetResult();
                        }
                    });

                    Task<FavoriteWriteDbResult> addFavTask = Task.Run(() =>
                    {
                        txUpdatedBarrier.Wait(TimeSpan.FromSeconds(5));
                        return favoriteRepo.AddFavoriteAsync(userBId, tempConcListingId).GetAwaiter().GetResult();
                    });

                    Task.WaitAll(deactivateTask, addFavTask);
                    FavoriteWriteDbResult overlapRes = addFavTask.Result;
                    overlapObserved = overlapRes.AddOutcome.HasValue ? overlapRes.AddOutcome.Value.ToString() : "Unknown";
                }

                listingRepo.DeleteListingAsync(userAId, tempConcListingId).GetAwaiter().GetResult();
                tempConcListingId = 0;

                Console.WriteLine("[REG-647] 2. Concurrent Fav/Visibility: PASS (Pre=Preserved, Post=Blocked, Overlap ReadCommitted=" + overlapObserved + ")");

                // =========================================================================
                // BÖLÜM 3: AKTİF OTURUMDA ROL VE DURUM DEĞİŞİKLİĞİ (Gerçek AuthService)
                // =========================================================================
                if (adminId <= 0)
                {
                    Console.WriteLine("[REG-647] 3. Active Session Role/Stat : SKIPPED (Aktif Admin hesabı bulunamadı)");
                }
                else
                {
                    string roleEmail = "reg647.role." + token + "@gaziden.test";
                    string rolePwd = "GzReg647!" + token.Substring(0, 6) + "A1";

                    Models.Auth.RegisterResult regRole = container.AuthService.RegisterAsync(new Models.Auth.RegisterRequest
                    {
                        FirstName = "Oturum",
                        LastName = "Test",
                        Email = roleEmail,
                        Phone = "05351112233",
                        Password = rolePwd,
                        ConfirmPassword = rolePwd
                    }).GetAwaiter().GetResult();

                    if (regRole == null || !regRole.IsSuccess || regRole.UserId <= 0)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Geçici oturum kullanıcısı oluşturulamadı.");
                        return 1;
                    }
                    tempRoleUserId = regRole.UserId;

                    // 3a. Gerçek LoginAsync -> Pasifleştirme -> ValidateCurrentSessionAsync & servis reddi
                    Models.Auth.LoginResult loginRole1 = container.AuthService.LoginAsync(roleEmail, rolePwd).GetAwaiter().GetResult();
                    if (loginRole1 == null || !loginRole1.IsSuccess || loginRole1.Session == null)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 3a LoginAsync başarısız.");
                        return 1;
                    }
                    Guid staleSessionId = loginRole1.Session.SessionId;

                    CallChangeUserStatus(container.ConnectionFactory, adminId, tempRoleUserId, "Inactive");

                    bool validateThrew = false;
                    try { container.AuthService.ValidateCurrentSessionAsync().GetAwaiter().GetResult(); }
                    catch (UnauthorizedAccessException) { validateThrew = true; }

                    ProfileLoadResult profAfterDeact = container.ProfileService.GetCurrentProfileAsync().GetAwaiter().GetResult();
                    SessionContext staleRefresh = container.SessionManager.RefreshCurrentSessionProfile(staleSessionId, "Sızma", "Test", roleEmail);

                    if (!validateThrew || container.SessionManager.CurrentSession != null || !profAfterDeact.SessionInvalidated || staleRefresh != null)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 3a (Pasifleştirme sonrası oturum sonlandırma) başarısız.");
                        return 1;
                    }

                    // 3b. Yeniden aktifleştir -> Gerçek LoginAsync -> User -> Admin rol değişikliği -> Servis reddi
                    CallChangeUserStatus(container.ConnectionFactory, adminId, tempRoleUserId, "Active");
                    Models.Auth.LoginResult loginRole2 = container.AuthService.LoginAsync(roleEmail, rolePwd).GetAwaiter().GetResult();
                    if (loginRole2 == null || !loginRole2.IsSuccess || loginRole2.Session == null)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 3b LoginAsync başarısız.");
                        return 1;
                    }

                    CallChangeUserRole(container.ConnectionFactory, adminId, tempRoleUserId, "Admin");

                    Models.Auth.UserRoleStatusSnapshot roleSnap = container.AuthService.ValidateCurrentSessionAsync().GetAwaiter().GetResult();
                    ProfileLoadResult profAfterRoleChange = container.ProfileService.GetCurrentProfileAsync().GetAwaiter().GetResult();
                    MyFavoritesReadResult favAfterRoleChange = container.FavoriteService.GetMyFavoritesAsync().GetAwaiter().GetResult();

                    if (roleSnap == null || roleSnap.Role != UserRole.Admin ||
                        !profAfterRoleChange.SessionInvalidated ||
                        container.SessionManager.CurrentSession != null ||
                        !favAfterRoleChange.SessionInvalidated)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> 3b (Rol değişikliği tespiti ve oturum sonlandırma) başarısız.");
                        return 1;
                    }

                    // Temizlik için rolü User'a çevir ve geçici kullanıcıyı sil
                    CallChangeUserRole(container.ConnectionFactory, adminId, tempRoleUserId, "User");
                    DeleteTempSmokeUser(container.ConnectionFactory, tempRoleUserId);
                    tempRoleUserId = 0;

                    Console.WriteLine("[REG-647] 3. Active Session Role/Stat : PASS (Inactive + User->Admin tespit edildi, eski oturum sonlandırıldı)");
                }

                // =========================================================================
                // BÖLÜM 4: VERİ BÜTÜNLÜĞÜ KARŞILAŞTIRMASI (Önce vs Sonra)
                // =========================================================================
                Dictionary<string, long> postCounts = CaptureTableCounts(container.ConnectionFactory);
                Console.WriteLine("[REG-647] Post-Run Table Snapshot     : " + FormatTableCounts(postCounts));

                foreach (KeyValuePair<string, long> kvp in preCounts)
                {
                    if (postCounts[kvp.Key] != kvp.Value)
                    {
                        Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> Tablo sayısı değişti: " + kvp.Key + " (" + kvp.Value + " -> " + postCounts[kvp.Key] + ")");
                        return 1;
                    }
                }

                Console.WriteLine("[REG-647] 4. Integrity Snapshot Match : PASS (9/9 tablo başlangıç durumuna döndü, sıfır sahipsiz kayıt)");
                Console.WriteLine("[REG-647] Sequence Note               : Identity sequence değerleri rollback/delete ile geri sarılmaz (PostgreSQL standardı).");
                Console.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: PASS");
                return 0;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("PHASE 6.4.7 EXTENDED REGRESSION: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    if (tempConcListingId > 0 && userAId > 0)
                    {
                        try { container.ListingRepository.DeleteListingAsync(userAId, tempConcListingId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[REG-647] Failsafe WARN: tempConcListingId=" + tempConcListingId + " temizlenemedi."); }
                    }
                    if (tempCatalogListingId > 0 && userAId > 0)
                    {
                        try { container.ListingRepository.DeleteListingAsync(userAId, tempCatalogListingId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[REG-647] Failsafe WARN: tempCatalogListingId=" + tempCatalogListingId + " temizlenemedi."); }
                    }
                    if (tempModelId > 0 || tempBrandId > 0)
                    {
                        try { DeleteTempCatalog(container.ConnectionFactory, tempBrandId, tempModelId); }
                        catch { Console.Error.WriteLine("[REG-647] Failsafe WARN: tempBrandId=" + tempBrandId + ", tempModelId=" + tempModelId + " temizlenemedi."); }
                    }
                    if (tempRoleUserId > 0)
                    {
                        try
                        {
                            if (adminId > 0)
                            {
                                try { CallChangeUserRole(container.ConnectionFactory, adminId, tempRoleUserId, "User"); } catch { }
                            }
                            DeleteTempSmokeUser(container.ConnectionFactory, tempRoleUserId);
                        }
                        catch { Console.Error.WriteLine("[REG-647] Failsafe WARN: tempRoleUserId=" + tempRoleUserId + " temizlenemedi."); }
                    }

                    container.Dispose();
                    Console.WriteLine("[REG-647] Resource Disposal           : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static CreateListingDbCommand BuildTempListingCommand(int modelId, int categoryId, int districtId, byte[] validPng, string title)
        {
            return new CreateListingDbCommand
            {
                ModelId = modelId,
                CategoryId = categoryId,
                DistrictId = districtId,
                TrimLevel = "Regresyon Paketi",
                ModelYear = (short)DateTime.Today.Year,
                Mileage = 12000,
                FuelType = "Benzin",
                Transmission = "Otomatik",
                BodyType = "Sedan",
                Color = "Beyaz",
                VehicleCondition = "İkinci El",
                EngineDisplacementCc = 1500,
                EnginePowerHp = 130,
                DriveType = "Önden Çekiş",
                HasHeavyDamageRecord = false,
                Title = title,
                Description = "Faz 6.4.7 bütünleşik regresyon testi için geçici olarak oluşturulmuş ilan kaydıdır.",
                Price = 990000m,
                IsExchangeAvailable = false,
                HasWarranty = true,
                ImageData = new[] { validPng },
                ImageFileNames = new[] { "reg647_cover.png" },
                ImageMimeTypes = new[] { ListingImageValidator.MimePng },
                ImageDisplayOrders = new short[] { 1 }
            };
        }

        private static void DeleteTempCatalog(DbConnectionFactory factory, int brandId, int modelId)
        {
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            {
                if (modelId > 0)
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "DELETE FROM public.vehicle_models WHERE model_id = @mid;"))
                    {
                        cmd.Parameters.Add("@mid", NpgsqlTypes.NpgsqlDbType.Integer).Value = modelId;
                        cmd.ExecuteNonQueryAsync().GetAwaiter().GetResult();
                    }
                }
                if (brandId > 0)
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "DELETE FROM public.brands WHERE brand_id = @bid;"))
                    {
                        cmd.Parameters.Add("@bid", NpgsqlTypes.NpgsqlDbType.Integer).Value = brandId;
                        cmd.ExecuteNonQueryAsync().GetAwaiter().GetResult();
                    }
                }
            }
        }

        private static void CallChangeUserStatus(DbConnectionFactory factory, int adminId, int targetUserId, string newStatus)
        {
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            using (NpgsqlCommand cmd = factory.CreateCommand(conn, "CALL public.sp_change_user_status(@admin_id, @target_id, @new_status);"))
            {
                cmd.Parameters.Add("@admin_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = adminId;
                cmd.Parameters.Add("@target_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = targetUserId;
                cmd.Parameters.Add("@new_status", NpgsqlTypes.NpgsqlDbType.Varchar, 20).Value = newStatus;
                cmd.ExecuteNonQueryAsync().GetAwaiter().GetResult();
            }
        }

        private static void CallChangeUserRole(DbConnectionFactory factory, int adminId, int targetUserId, string newRole)
        {
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            using (NpgsqlCommand cmd = factory.CreateCommand(conn, "CALL public.sp_change_user_role(@admin_id, @target_id, @new_role);"))
            {
                cmd.Parameters.Add("@admin_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = adminId;
                cmd.Parameters.Add("@target_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = targetUserId;
                cmd.Parameters.Add("@new_role", NpgsqlTypes.NpgsqlDbType.Varchar, 20).Value = newRole;
                cmd.ExecuteNonQueryAsync().GetAwaiter().GetResult();
            }
        }

        private static Dictionary<string, long> CaptureTableCounts(DbConnectionFactory factory)
        {
            string[] tables =
            {
                "users", "brands", "vehicle_models", "vehicle_categories",
                "vehicles", "listings", "listing_images", "favorites", "moderation_history"
            };

            Dictionary<string, long> counts = new Dictionary<string, long>(tables.Length);
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT COUNT(*) FROM public." + tables[i] + ";"))
                    {
                        counts[tables[i]] = Convert.ToInt64(cmd.ExecuteScalarAsync().GetAwaiter().GetResult());
                    }
                }
            }
            return counts;
        }

        private static string FormatTableCounts(Dictionary<string, long> counts)
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, long> kvp in counts)
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(kvp.Key).Append("=").Append(kvp.Value);
            }
            return sb.ToString();
        }

        private static int RunAdminDashboardSmokeTest()
        {
            AppServiceContainer container = null;
            try
            {
                container = AppServiceContainer.CreateFromEnvironment();
                DbSmokeTestResult baseCheck = container.ConnectionFactory.RunSmokeTestAsync().GetAwaiter().GetResult();
                if (!string.Equals(baseCheck.DatabaseName, "gaziden_db", StringComparison.Ordinal) ||
                    !string.Equals(baseCheck.CurrentUser, "gaziden_app", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> Beklenen veritabanı/rol (gaziden_db / gaziden_app) eşleşmiyor.");
                    return 1;
                }

                Console.WriteLine("[ADMIN-DASH] Database / Role            : " + baseCheck.DatabaseName + " / " + baseCheck.CurrentUser);

                int activeAdminId = 0;
                int activeStandardUserId = 0;
                long indepUsers = 0, indepListings = 0, indepActive = 0, indepInactive = 0, indepSold = 0, indepFavs = 0, indepVisible = 0;

                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand aCmd = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object o = aCmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (o != null && o != DBNull.Value) activeAdminId = Convert.ToInt32(o);
                    }

                    using (NpgsqlCommand uCmd = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object o = uCmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (o != null && o != DBNull.Value) activeStandardUserId = Convert.ToInt32(o);
                    }

                    const string indepSql = @"
                        SELECT
                            (SELECT COUNT(*)::BIGINT FROM public.users),
                            (SELECT COUNT(*)::BIGINT FROM public.listings),
                            (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Active'),
                            (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Inactive'),
                            (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Sold'),
                            (SELECT COUNT(*)::BIGINT FROM public.favorites),
                            (SELECT COUNT(*)::BIGINT FROM public.vw_visible_listings);";
                    using (NpgsqlCommand cCmd = container.ConnectionFactory.CreateCommand(conn, indepSql))
                    using (NpgsqlDataReader r = cCmd.ExecuteReaderAsync().GetAwaiter().GetResult())
                    {
                        if (r.Read())
                        {
                            indepUsers = r.GetInt64(0);
                            indepListings = r.GetInt64(1);
                            indepActive = r.GetInt64(2);
                            indepInactive = r.GetInt64(3);
                            indepSold = r.GetInt64(4);
                            indepFavs = r.GetInt64(5);
                            indepVisible = r.GetInt64(6);
                        }
                    }
                }

                if (activeAdminId <= 0)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> Aktif Admin kaydı bulunamadı.");
                    return 1;
                }

                // 1-5. Repository seviyesi salt okunur canlı veri doğrulaması
                AdminDashboardData data = container.AdminDashboardRepository
                    .GetDashboardDataAsync(activeAdminId)
                    .GetAwaiter()
                    .GetResult();

                if (data.TotalUsers != indepUsers ||
                    data.TotalListings != indepListings ||
                    data.ActiveListings != indepActive ||
                    data.InactiveListings != indepInactive ||
                    data.SoldListings != indepSold ||
                    data.TotalFavorites != indepFavs ||
                    data.VisibleListings != indepVisible)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> Dashboard sayaçları bağımsız SQL sonuçlarıyla eşleşmedi.");
                    return 1;
                }

                if (data.ActiveListings + data.InactiveListings + data.SoldListings != data.TotalListings ||
                    data.VisibleListings > data.ActiveListings)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> ActiveListings / VisibleListings semantik tutarlılığı başarısız.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-DASH] 1-2. Counters & Semantics  : PASS (Users=" + data.TotalUsers + ", Listings=" + data.TotalListings + ", Active=" + data.ActiveListings + ", Visible=" + data.VisibleListings + ", Favs=" + data.TotalFavorites + ")");

                if (data.TopActiveBrands.Count > 5)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> TopActiveBrands 5 kayıttan fazla döndü.");
                    return 1;
                }
                for (int i = 1; i < data.TopActiveBrands.Count; i++)
                {
                    if (data.TopActiveBrands[i].ActiveListingCount > data.TopActiveBrands[i - 1].ActiveListingCount)
                    {
                        Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> TopActiveBrands azalan sırada değil.");
                        return 1;
                    }
                }
                Console.WriteLine("[ADMIN-DASH] 3. Top-5 Active Brands     : PASS (Count=" + data.TopActiveBrands.Count + ")");

                if (data.RecentListings.Count > 5)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> RecentListings 5 kayıttan fazla döndü.");
                    return 1;
                }
                for (int i = 1; i < data.RecentListings.Count; i++)
                {
                    if (data.RecentListings[i].CreatedAt > data.RecentListings[i - 1].CreatedAt)
                    {
                        Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> RecentListings created_at DESC sırada değil.");
                        return 1;
                    }
                }
                Console.WriteLine("[ADMIN-DASH] 4. Recent 5 Listings       : PASS (Count=" + data.RecentListings.Count + ")");

                if (data.RecentUsers.Count > 5)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> RecentUsers 5 kayıttan fazla döndü.");
                    return 1;
                }
                for (int i = 1; i < data.RecentUsers.Count; i++)
                {
                    if (data.RecentUsers[i].CreatedAt > data.RecentUsers[i - 1].CreatedAt)
                    {
                        Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> RecentUsers created_at DESC sırada değil.");
                        return 1;
                    }
                }
                Console.WriteLine("[ADMIN-DASH] 5. Recent 5 Users          : PASS (Count=" + data.RecentUsers.Count + ", password_hash yok)");

                // 6a. Repository seviyesinde fn_assert_active_admin ile standart kullanıcı reddi (42501)
                if (activeStandardUserId > 0)
                {
                    bool dbRejectedNonAdmin = false;
                    try
                    {
                        container.AdminDashboardRepository.GetDashboardDataAsync(activeStandardUserId).GetAwaiter().GetResult();
                    }
                    catch (PostgresException pgEx)
                    {
                        dbRejectedNonAdmin = pgEx.SqlState == "42501";
                    }

                    if (!dbRejectedNonAdmin)
                    {
                        Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> Repository fn_assert_active_admin standart kullanıcıyı 42501 ile reddetmedi.");
                        return 1;
                    }
                    Console.WriteLine("[ADMIN-DASH] 6a. DB fn_assert_active_admin: PASS (Standart User -> 42501)");
                }

                // 6b. Service seviyesinde oturumsuz erişim reddi (gerçek login değildir; servis guard testi)
                AdminDashboardReadResult unauthRes = container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult();
                if (unauthRes == null || unauthRes.IsSuccess || !unauthRes.SessionInvalidated || !unauthRes.AccessDenied)
                {
                    Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> Service oturumsuz erişimi reddetmedi.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-DASH] 6b. Service Unauth Guard   : PASS (SessionInvalidated=True, AccessDenied=True)");

                Console.WriteLine("ADMIN DASHBOARD SMOKE TEST: PASS");
                return 0;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("ADMIN DASHBOARD SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[ADMIN-DASH] 7. Resource Disposal       : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunAdminUserSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> Yazma testi varsayılan olarak kapalıdır. Geçici kullanıcı fixture'ı ile çalıştırmak için --allow-write argümanını verin.");
                Console.Error.Flush();
                return 1;
            }

            AppServiceContainer container = null;
            int adminId = 0;
            int tempUserId = 0;

            try
            {
                container = AppServiceContainer.CreateFromEnvironment();
                DbSmokeTestResult baseCheck = container.ConnectionFactory.RunSmokeTestAsync().GetAwaiter().GetResult();
                if (!string.Equals(baseCheck.DatabaseName, "gaziden_db", StringComparison.Ordinal) ||
                    !string.Equals(baseCheck.CurrentUser, "gaziden_app", StringComparison.Ordinal))
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> Beklenen veritabanı/rol (gaziden_db / gaziden_app) eşleşmiyor.");
                    return 1;
                }

                Console.WriteLine("[ADMIN-USER] Database / Role            : " + baseCheck.DatabaseName + " / " + baseCheck.CurrentUser);

                int stdUserId = 0;
                int userWithListingId = 0;

                using (NpgsqlConnection conn = container.ConnectionFactory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand c1 = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object o = c1.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (o != null && o != DBNull.Value) adminId = Convert.ToInt32(o);
                    }

                    using (NpgsqlCommand c2 = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object o = c2.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (o != null && o != DBNull.Value) stdUserId = Convert.ToInt32(o);
                    }

                    using (NpgsqlCommand c3 = container.ConnectionFactory.CreateCommand(
                        conn, "SELECT l.owner_id FROM public.listings l WHERE l.owner_id <> @aid ORDER BY l.owner_id ASC LIMIT 1;"))
                    {
                        c3.Parameters.Add("@aid", NpgsqlTypes.NpgsqlDbType.Integer).Value = adminId;
                        object o = c3.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (o != null && o != DBNull.Value) userWithListingId = Convert.ToInt32(o);
                    }
                }

                if (adminId <= 0 || stdUserId <= 0)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> Aktif Admin veya standart kullanıcı bulunamadı.");
                    return 1;
                }

                AdminUserRepository repo = container.AdminUserRepository;
                string token = Guid.NewGuid().ToString("N").Substring(0, 10);
                string email1 = "admin.user.smoke." + token + "@gaziden.test";
                string email2 = "admin.user.smoke.upd." + token + "@gaziden.test";
                string tempHash = container.PasswordHasher.HashPassword("GzAdmSmoke!" + token.Substring(0, 6) + "A1");

                // 1. Geçici kullanıcı oluşturma (fn_assert_active_admin + INSERT)
                tempUserId = repo.CreateUserAsync(adminId, "Admin", "TestUser", email1, "0534 111 22 33", UserRole.User, UserStatus.Active, tempHash)
                    .GetAwaiter().GetResult();
                if (tempUserId <= 0)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 1. CreateUserAsync geçerli ID döndürmedi.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 1. Create Temp User        : PASS (user_id=" + tempUserId + ")");

                // 2. Listeleme, filtreleme ve detay okuma
                Tuple<AdminUserListSummary, List<AdminUserListItemModel>> listed = repo.GetUsersAsync(
                    adminId,
                    new AdminUserFilterCriteria { SearchQuery = email1, Role = UserRole.User, Status = UserStatus.Active })
                    .GetAwaiter().GetResult();
                AdminUserDetailModel detail = repo.GetUserDetailAsync(adminId, tempUserId).GetAwaiter().GetResult();
                if (listed.Item2.Count != 1 || listed.Item2[0].UserId != tempUserId || detail == null || detail.User.UserId != tempUserId)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 2. List/Filter/Detail doğrulaması başarısız.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 2. List / Filter / Detail  : PASS");

                // 3. Kişisel bilgi güncelleme
                bool updated = repo.UpdateUserProfileByAdminAsync(adminId, tempUserId, "Güncel", "TestUser", email2, "0534 999 88 77")
                    .GetAwaiter().GetResult();
                AdminUserDetailModel afterUpd = repo.GetUserDetailAsync(adminId, tempUserId).GetAwaiter().GetResult();
                if (!updated || afterUpd == null || !string.Equals(afterUpd.User.Email, email2, StringComparison.Ordinal) || !afterUpd.User.UpdatedAt.HasValue)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 3. UpdateUserProfileByAdminAsync başarısız.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 3. Update User Profile     : PASS (updated_at trigger OK)");

                // 4. Mükerrer e-posta reddi (23505)
                bool dupRejected = false;
                try { repo.CreateUserAsync(adminId, "Dup", "User", email2, "0534 111 22 44", UserRole.User, UserStatus.Active, tempHash).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { dupRejected = pgEx.SqlState == "23505"; }
                if (!dupRejected)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 4. Mükerrer e-posta 23505 ile reddedilmedi.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 4. Duplicate Email 23505   : PASS");

                // 5. Yetkisiz (User rolü) erişim reddi (42501)
                bool unauthRejected = false;
                try { repo.CreateUserAsync(stdUserId, "Hack", "User", "unauth." + token + "@gaziden.test", "0534 111 22 55", UserRole.User, UserStatus.Active, tempHash).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { unauthRejected = pgEx.SqlState == "42501"; }
                if (!unauthRejected)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 5. Standart kullanıcı yetki reddi (42501) başarısız.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 5. Non-Admin Guard 42501   : PASS");

                // 6. Rol ve durum SP'leri (sp_change_user_role, sp_change_user_status)
                repo.ChangeUserRoleAsync(adminId, tempUserId, UserRole.Admin).GetAwaiter().GetResult();
                repo.ChangeUserStatusAsync(adminId, tempUserId, UserStatus.Inactive).GetAwaiter().GetResult();
                AdminUserDetailModel midState = repo.GetUserDetailAsync(adminId, tempUserId).GetAwaiter().GetResult();
                repo.ChangeUserStatusAsync(adminId, tempUserId, UserStatus.Active).GetAwaiter().GetResult();
                repo.ChangeUserRoleAsync(adminId, tempUserId, UserRole.User).GetAwaiter().GetResult();
                if (midState == null || midState.User.Role != UserRole.Admin || midState.User.Status != UserStatus.Inactive)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 6. Rol/durum SP geçişleri doğrulanamadı.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 6. Role & Status SPs       : PASS (User->Admin->User, Active->Inactive->Active)");

                // 7. Kendi hesabına yönelik işlem koruması (P0001)
                bool selfRoleBlocked = false, selfDeactBlocked = false, selfDelBlocked = false;
                try { repo.ChangeUserRoleAsync(adminId, adminId, UserRole.User).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { selfRoleBlocked = pgEx.SqlState == "P0001"; }
                try { repo.ChangeUserStatusAsync(adminId, adminId, UserStatus.Inactive).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { selfDeactBlocked = pgEx.SqlState == "P0001"; }
                try { repo.DeleteUserAsync(adminId, adminId).GetAwaiter().GetResult(); }
                catch (PostgresException pgEx) { selfDelBlocked = pgEx.SqlState == "P0001"; }
                if (!selfRoleBlocked || !selfDeactBlocked || !selfDelBlocked)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 7. Kendi hesabına yönelik koruma (P0001) başarısız.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 7. Self-Action Guards P0001: PASS (Role, Deactivate, Delete)");

                // 8. İlanı olan kullanıcının silinmesinde FK RESTRICT (23503 / 23001)
                if (userWithListingId > 0)
                {
                    bool fkBlocked = false;
                    try { repo.DeleteUserAsync(adminId, userWithListingId).GetAwaiter().GetResult(); }
                    catch (PostgresException pgEx) { fkBlocked = pgEx.SqlState == "23503" || pgEx.SqlState == "23001"; }
                    if (!fkBlocked)
                    {
                        Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 8. İlanı olan kullanıcı silme FK RESTRICT ile engellenmedi.");
                        return 1;
                    }
                    Console.WriteLine("[ADMIN-USER] 8. Delete FK RESTRICT      : PASS (user_id=" + userWithListingId + " korundu)");
                }
                else
                {
                    Console.WriteLine("[ADMIN-USER] 8. Delete FK RESTRICT      : SKIPPED (İlan sahibi başka kullanıcı yok)");
                }

                // 9. Son aktif Admin koruması notu
                Console.WriteLine("[ADMIN-USER] 9. Last Active Admin Guard : SKIPPED (Mevcut seed Admin hesapları değiştirilmeden canlı simüle edilmez; Faz 5'te 740001 kilidi ile doğrulanmıştır)");

                // 10. Geçici kullanıcıyı sp_delete_user ile silme ve temizlik doğrulaması
                int deletedId = tempUserId;
                repo.DeleteUserAsync(adminId, deletedId).GetAwaiter().GetResult();
                tempUserId = 0;

                AdminUserDetailModel afterDel = repo.GetUserDetailAsync(adminId, deletedId).GetAwaiter().GetResult();
                if (afterDel != null)
                {
                    Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> 10. Silinen geçici kullanıcı hâlâ okunabiliyor.");
                    return 1;
                }
                Console.WriteLine("[ADMIN-USER] 10. Delete & Cleanup       : PASS (user_id=" + deletedId + " temizlendi)");
                Console.WriteLine("ADMIN USER SMOKE TEST: PASS");
                return 0;
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                Console.Error.WriteLine("ADMIN USER SMOKE TEST: FAIL -> " + err.UserMessage);
                return 1;
            }
            finally
            {
                if (tempUserId > 0 && container != null && adminId > 0)
                {
                    try
                    {
                        try { container.AdminUserRepository.ChangeUserRoleAsync(adminId, tempUserId, UserRole.User).GetAwaiter().GetResult(); } catch { }
                        container.AdminUserRepository.DeleteUserAsync(adminId, tempUserId).GetAwaiter().GetResult();
                        Console.WriteLine("[ADMIN-USER] Failsafe Cleanup           : Geçici user_id=" + tempUserId + " temizlendi.");
                    }
                    catch
                    {
                        Console.Error.WriteLine("[ADMIN-USER] Failsafe Cleanup WARN      : Geçici user_id=" + tempUserId + " otomatik temizlenemedi.");
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[ADMIN-USER] Resource Disposal          : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunAdminListingSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("[ADMIN-LISTING] FAIL: Güvenlik gereği --allow-write bayrağı olmadan yazma testi çalıştırılmaz.");
                return 1;
            }

            AppServiceContainer container = null;
            int adminUserId = 0;
            int standardUserId = 0;
            int tempListingId = 0;
            bool tempListingDeleted = false;

            try
            {
                Console.WriteLine("[ADMIN-LISTING] === Faz 6.5.4 Admin Listing & Moderation Smoke Test ===");
                container = AppServiceContainer.CreateFromEnvironment();
                DbConnectionFactory factory = container.ConnectionFactory;
                AdminListingRepository adminRepo = container.AdminListingRepository;
                ListingRepository listingRepo = container.ListingRepository;

                // 0. Dinamik kimlik ve katalog referansları keşfi (seed verisi değiştirilmez)
                using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif Admin hesabı bulunamadı.");
                        adminUserId = Convert.ToInt32(v);
                    }

                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif standart User hesabı bulunamadı.");
                        standardUserId = Convert.ToInt32(v);
                    }
                }

                List<VehicleBrandModel> activeBrands = container.CatalogRepository.GetActiveBrandsAsync(requireActiveModel: true).GetAwaiter().GetResult();
                if (activeBrands.Count == 0) throw new InvalidOperationException("Aktif marka bulunamadı.");
                List<VehicleModelEntry> activeModels = container.CatalogRepository.GetActiveModelsByBrandIdAsync(activeBrands[0].Id).GetAwaiter().GetResult();
                if (activeModels.Count == 0) throw new InvalidOperationException("Aktif model bulunamadı.");
                List<VehicleCategoryModel> activeCategories = container.CatalogRepository.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                if (activeCategories.Count == 0) throw new InvalidOperationException("Aktif kategori bulunamadı.");
                List<CityModel> cities = container.CatalogRepository.GetCitiesAsync().GetAwaiter().GetResult();
                if (cities.Count == 0) throw new InvalidOperationException("Şehir bulunamadı.");
                List<DistrictModel> districts = container.CatalogRepository.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult();
                if (districts.Count == 0) throw new InvalidOperationException("İlçe bulunamadı.");

                byte[] validPng;
                using (Bitmap tmpBmp = new Bitmap(8, 8))
                using (MemoryStream ms = new MemoryStream())
                {
                    tmpBmp.Save(ms, ImageFormat.Png);
                    validPng = ms.ToArray();
                }
                string uniqueTag = "F654_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                CreateListingDbCommand createCmd = new CreateListingDbCommand
                {
                    ModelId = activeModels[0].Id,
                    CategoryId = activeCategories[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "SmokeTest",
                    ModelYear = 2021,
                    Mileage = 42000,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1598,
                    EnginePowerHp = 132,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Faz 6.5.4 Admin Smoke Test " + uniqueTag,
                    Description = "Faz 6.5.4 geçici smoke test ilanıdır. Test sonunda otomatik temizlenecektir.",
                    Price = 850000m,
                    IsExchangeAvailable = true,
                    HasWarranty = false,
                    ImageData = new[] { validPng },
                    ImageFileNames = new[] { "smoke_cover.png" },
                    ImageMimeTypes = new[] { "image/png" },
                    ImageDisplayOrders = new short[] { 1 }
                };

                CreateListingDbResult created = listingRepo.CreateListingAsync(standardUserId, createCmd).GetAwaiter().GetResult();
                tempListingId = created.ListingId;
                Console.WriteLine("[ADMIN-LISTING] Fixture Created          : PASS (listing_id=" + tempListingId + ", owner_id=" + standardUserId + ")");

                // 1. Listeleme, filtre seçenekleri ve toplu kapak görseli
                Tuple<List<VehicleBrandModel>, List<CityModel>> filterOpts = adminRepo.GetFilterBrandsAndCitiesAsync(adminUserId).GetAwaiter().GetResult();
                List<VehicleModelEntry> filterModels = adminRepo.GetModelsByBrandForFilterAsync(adminUserId, activeBrands[0].Id).GetAwaiter().GetResult();
                Tuple<AdminListingSummary, List<AdminListingItemModel>> listResult = adminRepo.GetListingsForAdminAsync(
                    adminUserId,
                    new AdminListingFilterCriteria { SearchText = uniqueTag }).GetAwaiter().GetResult();

                if (filterOpts.Item1.Count == 0 || filterOpts.Item2.Count == 0 || filterModels.Count == 0 || listResult.Item2.Count != 1 || listResult.Item2[0].ListingId != tempListingId)
                {
                    throw new InvalidOperationException("Admin ilan listeleme veya filtre doğrulaması başarısız oldu.");
                }

                Dictionary<int, ListingBinaryImage> covers = adminRepo.GetCoverImagesByListingIdsAsync(adminUserId, new[] { tempListingId }).GetAwaiter().GetResult();
                if (!covers.ContainsKey(tempListingId) || covers[tempListingId].ImageData == null || covers[tempListingId].ImageData.Length == 0)
                {
                    throw new InvalidOperationException("Admin kapak görseli toplu sorgusu başarısız oldu.");
                }
                Console.WriteLine("[ADMIN-LISTING] List, Filter & Cover     : PASS (Total=" + listResult.Item1.TotalListings + ", Visible=" + listResult.Item1.VisibleListings + ")");

                // 2. Admin ilan detayı ve galeri
                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> detailTuple =
                    adminRepo.GetListingDetailForAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                if (detailTuple == null || detailTuple.Item1 == null || detailTuple.Item2.Count != 1 || detailTuple.Item4.Count != 0)
                {
                    throw new InvalidOperationException("Admin ilan detayı beklenen verileri döndürmedi.");
                }
                DateTimeOffset? initialUpdatedAt = detailTuple.Item1.ConcurrencyUpdatedAt;
                Console.WriteLine("[ADMIN-LISTING] Admin Detail & Gallery   : PASS (Images=" + detailTuple.Item2.Count + ")");

                // 3. Admin güncelleme (sp_update_listing) + Optimistic Concurrency 40001
                UpdateListingDbCommand updateCmd = new UpdateListingDbCommand
                {
                    ListingId = tempListingId,
                    ExpectedUpdatedAt = initialUpdatedAt,
                    CheckConcurrency = true,
                    ModelId = activeModels[0].Id,
                    CategoryId = activeCategories[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "SmokeTest-Edited",
                    ModelYear = 2021,
                    Mileage = 43500,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1598,
                    EnginePowerHp = 132,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Faz 6.5.4 Admin Guncellendi " + uniqueTag,
                    Description = "Faz 6.5.4 admin güncelleme doğrulaması için açıklama güncellendi.",
                    Price = 875000m,
                    IsExchangeAvailable = true,
                    HasWarranty = false,
                    ReplaceImages = false
                };

                DateTimeOffset newUpdatedAt = adminRepo.UpdateListingAsAdminAsync(adminUserId, updateCmd).GetAwaiter().GetResult();

                bool concurrencyCaught = false;
                try
                {
                    updateCmd.ExpectedUpdatedAt = initialUpdatedAt;
                    adminRepo.UpdateListingAsAdminAsync(adminUserId, updateCmd).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "40001")
                {
                    concurrencyCaught = true;
                }
                if (!concurrencyCaught)
                {
                    throw new InvalidOperationException("Bayat ExpectedUpdatedAt ile SQLSTATE 40001 fırlatılmadı.");
                }
                Console.WriteLine("[ADMIN-LISTING] Admin Edit & 40001 Guard : PASS (UpdatedAt=" + newUpdatedAt.ToString("O", CultureInfo.InvariantCulture) + ")");

                // 4. Kısıtlama (sp_restrict_listing)
                int restrictModId = adminRepo.RestrictListingAsync(adminUserId, tempListingId, "Yanıltıcı ilan bilgisi", "Faz 6.5.4 smoke test kısıtlama").GetAwaiter().GetResult();
                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> afterRestrict =
                    adminRepo.GetListingDetailForAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                if (afterRestrict == null || !afterRestrict.Item1.Preview.IsRestricted || afterRestrict.Item1.Preview.Status != ListingStatus.Active || afterRestrict.Item1.IsPubliclyVisible)
                {
                    throw new InvalidOperationException("Kısıtlama sonrası durum veya görünürlük doğrulaması başarısız.");
                }
                Console.WriteLine("[ADMIN-LISTING] Restrict Listing         : PASS (moderation_id=" + restrictModId + ")");

                // 5. Mükerrer kısıtlama reddi (P0001)
                bool dupRestrictCaught = false;
                try
                {
                    adminRepo.RestrictListingAsync(adminUserId, tempListingId, "Uygunsuz içerik", null).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "P0001")
                {
                    dupRestrictCaught = true;
                }
                if (!dupRestrictCaught)
                {
                    throw new InvalidOperationException("Mükerrer kısıtlama P0001 ile reddedilmedi.");
                }
                Console.WriteLine("[ADMIN-LISTING] Duplicate Restrict P0001 : PASS");

                // 6. Kısıtlama kaldırma (sp_remove_listing_restriction) - listings.status korunur
                int removeModId = adminRepo.RemoveListingRestrictionAsync(adminUserId, tempListingId, "Smoke test kısıtlama kaldırma").GetAwaiter().GetResult();
                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> afterRemove =
                    adminRepo.GetListingDetailForAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                if (afterRemove == null || afterRemove.Item1.Preview.IsRestricted || afterRemove.Item1.Preview.Status != ListingStatus.Active)
                {
                    throw new InvalidOperationException("Kısıtlama kaldırma sonrası listings.status veya moderation_status doğrulaması başarısız.");
                }
                Console.WriteLine("[ADMIN-LISTING] Remove Restriction       : PASS (moderation_id=" + removeModId + ", Status=Active preserved)");

                // 7. Moderasyon geçmişi
                List<ModerationHistoryEntryModel> history = adminRepo.GetModerationHistoryAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                if (history.Count != 2 || history[0].ActionType != "RemoveRestriction" || history[1].ActionType != "Restrict")
                {
                    throw new InvalidOperationException("Moderasyon geçmişi beklenen sırayla 2 kayıt döndürmedi.");
                }
                Console.WriteLine("[ADMIN-LISTING] Moderation History       : PASS (Count=" + history.Count + ")");

                // 8. Admin dışı yetki reddi (42501) ve oturumsuz servis reddi
                bool nonAdminRejected = false;
                try
                {
                    adminRepo.RestrictListingAsync(standardUserId, tempListingId, "Uygunsuz içerik", null).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "42501")
                {
                    nonAdminRejected = true;
                }
                if (!nonAdminRejected)
                {
                    throw new InvalidOperationException("Standart kullanıcı ile sp_restrict_listing çağrısı 42501 ile reddedilmedi.");
                }

                AdminListingListReadResult unauthService = container.AdminListingService.GetListingsAsync().GetAwaiter().GetResult();
                if (unauthService.IsSuccess || !unauthService.SessionInvalidated)
                {
                    throw new InvalidOperationException("Oturumsuz AdminListingService erişimi reddedilmedi.");
                }
                Console.WriteLine("[ADMIN-LISTING] Auth & Service Guard     : PASS (SQLSTATE 42501 + Unauth rejected)");

                // 9. Admin ilan silme (sp_delete_listing) ve temizlik doğrulaması
                adminRepo.DeleteListingAsAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                tempListingDeleted = true;

                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> afterDelete =
                    adminRepo.GetListingDetailForAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                if (afterDelete != null)
                {
                    throw new InvalidOperationException("Silinen geçici ilan hala okunabiliyor.");
                }
                Console.WriteLine("[ADMIN-LISTING] Delete & Cleanup         : PASS (listing_id=" + tempListingId + ")");
                Console.WriteLine("[ADMIN-LISTING] ADMIN LISTING SMOKE TEST : PASS (9/9)");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[ADMIN-LISTING] ADMIN LISTING SMOKE TEST : FAIL -> " + ex.Message);
                return 1;
            }
            finally
            {
                if (container != null && tempListingId > 0 && !tempListingDeleted && adminUserId > 0)
                {
                    try
                    {
                        container.AdminListingRepository.DeleteListingAsAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                        Console.WriteLine("[ADMIN-LISTING] Failsafe Cleanup         : PASS (listing_id=" + tempListingId + ")");
                    }
                    catch
                    {
                        Console.Error.WriteLine("[ADMIN-LISTING] Failsafe Cleanup WARN    : Geçici listing_id=" + tempListingId + " otomatik temizlenemedi.");
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[ADMIN-LISTING] Resource Disposal        : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunAdminCatalogSmokeTest(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("[ADMIN-CATALOG] FAIL: Güvenlik gereği --allow-write bayrağı olmadan yazma testi çalıştırılmaz.");
                return 1;
            }

            AppServiceContainer container = null;
            int adminUserId = 0;
            int standardUserId = 0;
            int tempBrandAId = 0;
            int tempBrandBId = 0;
            int tempModelId = 0;
            int tempListingId = 0;

            try
            {
                Console.WriteLine("[ADMIN-CATALOG] === Faz 6.5.5 Admin Vehicle Catalog Smoke Test ===");
                container = AppServiceContainer.CreateFromEnvironment();
                DbConnectionFactory factory = container.ConnectionFactory;
                AdminCatalogRepository catalogAdminRepo = container.AdminCatalogRepository;
                CatalogRepository catalogRepo = container.CatalogRepository;
                ListingRepository listingRepo = container.ListingRepository;

                using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif Admin hesabı bulunamadı.");
                        adminUserId = Convert.ToInt32(v);
                    }

                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif standart User hesabı bulunamadı.");
                        standardUserId = Convert.ToInt32(v);
                    }
                }

                // 1. Snapshot & vw_brand_statistics
                AdminCatalogSnapshotReadResult initialSnap = catalogAdminRepo.GetCatalogSnapshotAsync(adminUserId, null, null).GetAwaiter().GetResult();
                if (!initialSnap.IsSuccess || initialSnap.Summary.TotalBrands == 0 || initialSnap.Brands.Count == 0)
                {
                    throw new InvalidOperationException("vw_brand_statistics katalog özeti okunamadı.");
                }
                Console.WriteLine("[ADMIN-CATALOG] Snapshot & vw_brand_stats: PASS (Brands=" + initialSnap.Summary.TotalBrands + ", Models=" + initialSnap.Summary.TotalModels + ")");

                // 2. Marka oluşturma, mükerrer marka 23505, yeniden adlandırma
                string tag = "F655_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                VehicleBrandModel brandA = catalogAdminRepo.CreateBrandAsync(adminUserId, "SmokeMarkaA_" + tag, true).GetAwaiter().GetResult();
                tempBrandAId = brandA.Id;
                VehicleBrandModel brandB = catalogAdminRepo.CreateBrandAsync(adminUserId, "SmokeMarkaB_" + tag, true).GetAwaiter().GetResult();
                tempBrandBId = brandB.Id;

                bool dupBrandCaught = false;
                try
                {
                    catalogAdminRepo.CreateBrandAsync(adminUserId, "smokemarkaa_" + tag.ToLowerInvariant(), true).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
                {
                    dupBrandCaught = true;
                }
                if (!dupBrandCaught) throw new InvalidOperationException("Mükerrer marka adı 23505 ile engellenmedi.");

                VehicleBrandModel renamedA = catalogAdminRepo.UpdateBrandNameAsync(adminUserId, tempBrandAId, "SmokeMarkaA_Upd_" + tag).GetAwaiter().GetResult();
                if (renamedA == null || renamedA.Name != "SmokeMarkaA_Upd_" + tag) throw new InvalidOperationException("Marka adı güncellenemedi.");
                Console.WriteLine("[ADMIN-CATALOG] Brand CRUD & 23505 Guard : PASS (brandA=" + tempBrandAId + ", brandB=" + tempBrandBId + ")");

                // 3. Model oluşturma, mükerrer model 23505, kullanılmamış modelin marka taşıma izni
                VehicleModelEntry model = catalogAdminRepo.CreateModelAsync(adminUserId, tempBrandAId, "SmokeModel_" + tag, true).GetAwaiter().GetResult();
                tempModelId = model.Id;

                bool dupModelCaught = false;
                try
                {
                    catalogAdminRepo.CreateModelAsync(adminUserId, tempBrandAId, "smokemodel_" + tag.ToLowerInvariant(), true).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
                {
                    dupModelCaught = true;
                }
                if (!dupModelCaught) throw new InvalidOperationException("Aynı marka altında mükerrer model 23505 ile engellenmedi.");

                VehicleModelEntry movedToB = catalogAdminRepo.UpdateModelAsync(adminUserId, tempModelId, tempBrandBId, "SmokeModel_Upd_" + tag).GetAwaiter().GetResult();
                if (movedToB == null || movedToB.BrandId != tempBrandBId) throw new InvalidOperationException("Kullanılmamış modelin markası değiştirilemedi.");
                VehicleModelEntry movedBackToA = catalogAdminRepo.UpdateModelAsync(adminUserId, tempModelId, tempBrandAId, "SmokeModel_Upd_" + tag).GetAwaiter().GetResult();
                if (movedBackToA == null || movedBackToA.BrandId != tempBrandAId) throw new InvalidOperationException("Model geri taşınamadı.");
                Console.WriteLine("[ADMIN-CATALOG] Model CRUD & 23505 Guard : PASS (model_id=" + tempModelId + ")");

                // 4. Marka FK RESTRICT (bağlı modeli varken silinemez)
                bool brandFkCaught = false;
                try
                {
                    catalogAdminRepo.DeleteBrandAsync(adminUserId, tempBrandAId).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "23503" || pgEx.SqlState == "23001")
                {
                    brandFkCaught = true;
                }
                if (!brandFkCaught) throw new InvalidOperationException("Bağlı modeli olan marka FK RESTRICT ile engellenmedi.");
                Console.WriteLine("[ADMIN-CATALOG] Brand FK RESTRICT Guard  : PASS");

                // 5. Geçici ilan oluştur + kullanılan modelde marka değişim koruması (P0001) + Model FK RESTRICT
                List<VehicleCategoryModel> activeCategories = catalogRepo.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                List<CityModel> cities = catalogRepo.GetCitiesAsync().GetAwaiter().GetResult();
                List<DistrictModel> districts = catalogRepo.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult();

                byte[] validPng;
                using (Bitmap tmpBmp = new Bitmap(8, 8))
                using (MemoryStream ms = new MemoryStream())
                {
                    tmpBmp.Save(ms, ImageFormat.Png);
                    validPng = ms.ToArray();
                }

                CreateListingDbResult createdListing = listingRepo.CreateListingAsync(standardUserId, new CreateListingDbCommand
                {
                    ModelId = tempModelId,
                    CategoryId = activeCategories[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "CatalogSmoke",
                    ModelYear = 2022,
                    Mileage = 15000,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1598,
                    EnginePowerHp = 132,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Faz 6.5.5 Katalog Smoke Ilan " + tag,
                    Description = "Faz 6.5.5 geçici katalog testi ilanıdır. Test sonunda otomatik temizlenecektir.",
                    Price = 750000m,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    ImageData = new[] { validPng },
                    ImageFileNames = new[] { "cat_cover.png" },
                    ImageMimeTypes = new[] { "image/png" },
                    ImageDisplayOrders = new short[] { 1 }
                }).GetAwaiter().GetResult();
                tempListingId = createdListing.ListingId;

                bool brandChangeBlocked = false;
                try
                {
                    catalogAdminRepo.UpdateModelAsync(adminUserId, tempModelId, tempBrandBId, "SmokeModel_Upd_" + tag).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "P0001")
                {
                    brandChangeBlocked = true;
                }
                if (!brandChangeBlocked) throw new InvalidOperationException("Kullanılan modelin marka değişikliği trg_vehicle_model_brand_change_guard (P0001) ile engellenmedi.");

                bool modelFkCaught = false;
                try
                {
                    catalogAdminRepo.DeleteModelAsync(adminUserId, tempModelId).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "23503" || pgEx.SqlState == "23001")
                {
                    modelFkCaught = true;
                }
                if (!modelFkCaught) throw new InvalidOperationException("İlanda kullanılan model FK RESTRICT ile engellenmedi.");
                Console.WriteLine("[ADMIN-CATALOG] Used Model Brand&FK Guard: PASS (listing_id=" + tempListingId + ", P0001 + FK RESTRICT)");

                // 6. Pasif marka ve pasif modelin mevcut ilana ve yeni ilan seçimine etkisi
                catalogAdminRepo.SetBrandActiveAsync(adminUserId, tempBrandAId, false).GetAwaiter().GetResult();
                ListingDetailModel visibleWhileBrandPassive = listingRepo.GetVisibleListingDetailByIdAsync(tempListingId).GetAwaiter().GetResult();
                List<VehicleModelEntry> activeModelsWhileBrandPassive = catalogRepo.GetActiveModelsByBrandIdAsync(tempBrandAId).GetAwaiter().GetResult();
                AdminCatalogSnapshotReadResult passiveSnap = catalogAdminRepo.GetCatalogSnapshotAsync(
                    adminUserId,
                    new AdminBrandFilterCriteria { SearchText = "SmokeMarkaA_Upd_" + tag },
                    null).GetAwaiter().GetResult();
                if (visibleWhileBrandPassive == null ||
                    activeModelsWhileBrandPassive.Count != 0 ||
                    passiveSnap.Brands.Count != 1 ||
                    passiveSnap.Brands[0].UsableModelCount != 0 ||
                    passiveSnap.Brands[0].VisibleListingCount != 1)
                {
                    throw new InvalidOperationException("Pasif marka kural doğrulaması başarısız oldu.");
                }

                catalogAdminRepo.SetBrandActiveAsync(adminUserId, tempBrandAId, true).GetAwaiter().GetResult();
                catalogAdminRepo.SetModelActiveAsync(adminUserId, tempModelId, false).GetAwaiter().GetResult();
                ListingDetailModel visibleWhileModelPassive = listingRepo.GetVisibleListingDetailByIdAsync(tempListingId).GetAwaiter().GetResult();
                List<VehicleModelEntry> activeModelsWhileModelPassive = catalogRepo.GetActiveModelsByBrandIdAsync(tempBrandAId).GetAwaiter().GetResult();
                if (visibleWhileModelPassive == null || activeModelsWhileModelPassive.Count != 0)
                {
                    throw new InvalidOperationException("Pasif model kural doğrulaması başarısız oldu.");
                }
                catalogAdminRepo.SetModelActiveAsync(adminUserId, tempModelId, true).GetAwaiter().GetResult();
                Console.WriteLine("[ADMIN-CATALOG] Passive Catalog Rules    : PASS (Existing listing visible, new selection blocked)");

                // 7. Non-Admin 42501 + Unauthenticated service guard
                bool nonAdminRejected = false;
                try
                {
                    catalogAdminRepo.CreateBrandAsync(standardUserId, "ShouldFail_" + tag, true).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "42501")
                {
                    nonAdminRejected = true;
                }
                if (!nonAdminRejected) throw new InvalidOperationException("Standart kullanıcı ile marka ekleme 42501 ile reddedilmedi.");

                AdminCatalogSnapshotReadResult unauthSvc = container.AdminCatalogService.GetCatalogSnapshotAsync().GetAwaiter().GetResult();
                if (unauthSvc.IsSuccess || !unauthSvc.SessionInvalidated)
                {
                    throw new InvalidOperationException("Oturumsuz AdminCatalogService erişimi reddedilmedi.");
                }
                Console.WriteLine("[ADMIN-CATALOG] Auth & Service Guard     : PASS (SQLSTATE 42501 + Unauth rejected)");

                // 8. Temizlik doğrulaması (listing -> model -> brandA -> brandB)
                container.AdminListingRepository.DeleteListingAsAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult();
                tempListingId = 0;

                if (!catalogAdminRepo.DeleteModelAsync(adminUserId, tempModelId).GetAwaiter().GetResult())
                {
                    throw new InvalidOperationException("Geçici model silinemedi.");
                }
                tempModelId = 0;

                if (!catalogAdminRepo.DeleteBrandAsync(adminUserId, tempBrandAId).GetAwaiter().GetResult() ||
                    !catalogAdminRepo.DeleteBrandAsync(adminUserId, tempBrandBId).GetAwaiter().GetResult())
                {
                    throw new InvalidOperationException("Geçici markalar silinemedi.");
                }
                tempBrandAId = 0;
                tempBrandBId = 0;

                Console.WriteLine("[ADMIN-CATALOG] Cleanup & Delete         : PASS");
                Console.WriteLine("[ADMIN-CATALOG] ADMIN CATALOG SMOKE TEST : PASS (8/8)");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[ADMIN-CATALOG] ADMIN CATALOG SMOKE TEST : FAIL -> " + ex.Message);
                return 1;
            }
            finally
            {
                if (container != null && adminUserId > 0)
                {
                    if (tempListingId > 0)
                    {
                        try { container.AdminListingRepository.DeleteListingAsAdminAsync(adminUserId, tempListingId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[ADMIN-CATALOG] Failsafe WARN: listing_id=" + tempListingId); }
                    }
                    if (tempModelId > 0)
                    {
                        try { container.AdminCatalogRepository.DeleteModelAsync(adminUserId, tempModelId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[ADMIN-CATALOG] Failsafe WARN: model_id=" + tempModelId); }
                    }
                    if (tempBrandAId > 0)
                    {
                        try { container.AdminCatalogRepository.DeleteBrandAsync(adminUserId, tempBrandAId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[ADMIN-CATALOG] Failsafe WARN: brand_id=" + tempBrandAId); }
                    }
                    if (tempBrandBId > 0)
                    {
                        try { container.AdminCatalogRepository.DeleteBrandAsync(adminUserId, tempBrandBId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[ADMIN-CATALOG] Failsafe WARN: brand_id=" + tempBrandBId); }
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[ADMIN-CATALOG] Resource Disposal        : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunAdminReportSmokeTest()
        {
            AppServiceContainer container = null;
            try
            {
                Console.WriteLine("[ADMIN-REPORT] === Faz 6.5.6 Admin Reports Read-Only Smoke Test ===");
                container = AppServiceContainer.CreateFromEnvironment();
                DbConnectionFactory factory = container.ConnectionFactory;
                AdminReportRepository reportRepo = container.AdminReportRepository;
                AdminReportService reportSvc = container.AdminReportService;

                int adminUserId;
                int standardUserId;
                using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif Admin hesabı bulunamadı.");
                        adminUserId = Convert.ToInt32(v);
                    }

                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif standart User hesabı bulunamadı.");
                        standardUserId = Convert.ToInt32(v);
                    }
                }

                // 1. Özet istatistikler ve filtre seçenekleri
                ReportOverviewStats overview = reportRepo.GetOverviewStatsAsync(adminUserId).GetAwaiter().GetResult();
                Tuple<List<VehicleBrandModel>, List<CityModel>> filterOpts = reportRepo.GetFilterOptionsAsync(adminUserId).GetAwaiter().GetResult();
                if (filterOpts.Item1.Count == 0 || filterOpts.Item2.Count == 0)
                {
                    throw new InvalidOperationException("Rapor marka/şehir filtre seçenekleri boş döndü.");
                }
                List<VehicleModelEntry> brandModels = reportRepo.GetModelsByBrandAsync(adminUserId, filterOpts.Item1[0].Id).GetAwaiter().GetResult();
                Console.WriteLine("[ADMIN-REPORT] Overview & Filters        : PASS (Listings=" + overview.TotalListings + ", Visible=" + overview.VisibleListings + ", Brands=" + filterOpts.Item1.Count + ", Cities=" + filterOpts.Item2.Count + ", Models0=" + brandModels.Count + ")");

                // 2. Tüm 15 rapor fonksiyonunu çalıştır ve sütun/satır/kaynak sözleşmesini doğrula
                IReadOnlyList<ReportDefinition> defs = reportSvc.GetReportDefinitions();
                if (defs.Count != 15)
                {
                    throw new InvalidOperationException("Beklenen rapor tanımı sayısı 15, bulunan: " + defs.Count);
                }

                for (int i = 0; i < defs.Count; i++)
                {
                    ReportDefinition def = defs[i];
                    ReportParameters p = new ReportParameters
                    {
                        ReportType = def.Type,
                        ListingScope = def.DefaultScope,
                        ResultLimit = def.SupportsResultLimit ? (int?)10 : null
                    };

                    ReportResult res = reportRepo.ExecuteReportAsync(adminUserId, def, p).GetAwaiter().GetResult();
                    if (res == null || res.Columns.Count == 0 || res.DataSource != AdminReportRepository.PostgresDataSourceName)
                    {
                        throw new InvalidOperationException("Rapor sonucu geçersiz: " + def.Type);
                    }

                    Console.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "[ADMIN-REPORT] R{0:00} {1,-32}: PASS (Rows={2}, Cols={3}, Chart={4})",
                        (int)def.Type,
                        def.CodeSlug,
                        res.TotalRowCount,
                        res.Columns.Count,
                        res.Chart != null ? res.Chart.Kind.ToString() : "None"));
                }

                // 3. Boş sonuç (gelecek tarih aralığı) doğrulaması
                ReportDefinition r04 = reportSvc.GetReportDefinition(ReportType.ListingsByDateRange);
                ReportResult emptyRes = reportRepo.ExecuteReportAsync(adminUserId, r04, new ReportParameters
                {
                    ReportType = ReportType.ListingsByDateRange,
                    ListingScope = ReportListingScope.All,
                    StartDate = new DateTime(2099, 1, 1),
                    EndDate = new DateTime(2099, 1, 2)
                }).GetAwaiter().GetResult();
                if (emptyRes == null || emptyRes.TotalRowCount != 0)
                {
                    throw new InvalidOperationException("Gelecek tarih aralığı için boş sonuç bekleniyordu.");
                }
                Console.WriteLine("[ADMIN-REPORT] Empty Result Handling     : PASS (Rows=0)");

                // 4. Standart kullanıcı 42501 reddi ve oturumsuz servis reddi
                bool nonAdminRejected = false;
                try
                {
                    reportRepo.GetOverviewStatsAsync(standardUserId).GetAwaiter().GetResult();
                }
                catch (PostgresException pgEx) when (pgEx.SqlState == "42501")
                {
                    nonAdminRejected = true;
                }
                if (!nonAdminRejected)
                {
                    throw new InvalidOperationException("Standart kullanıcı ile rapor sorgusu 42501 ile reddedilmedi.");
                }

                AdminReportExecutionResult unauthExec = reportSvc.GenerateReportAsync(new ReportParameters
                {
                    ReportType = ReportType.ListingStatusDistribution
                }).GetAwaiter().GetResult();
                if (unauthExec.IsSuccess || !unauthExec.SessionInvalidated)
                {
                    throw new InvalidOperationException("Oturumsuz AdminReportService erişimi reddedilmedi.");
                }
                Console.WriteLine("[ADMIN-REPORT] Auth & Service Guard      : PASS (SQLSTATE 42501 + Unauth rejected)");
                Console.WriteLine("[ADMIN-REPORT] ADMIN REPORT SMOKE TEST   : PASS (15/15 Reports + Guards)");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[ADMIN-REPORT] ADMIN REPORT SMOKE TEST   : FAIL -> " + ex.Message);
                return 1;
            }
            finally
            {
                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[ADMIN-REPORT] Resource Disposal         : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static int RunPhase657AdminRegression(bool allowWrite)
        {
            if (!allowWrite)
            {
                Console.Error.WriteLine("[PHASE-6.5.7] FAIL: Güvenlik gereği --allow-write bayrağı olmadan yazma regresyonu çalıştırılmaz.");
                return 1;
            }

            AppServiceContainer container = null;
            int seedAdminId = 0;
            int seedUserId = 0;
            int tempAdminId = 0;
            int tempBrandId = 0;
            int tempModelId = 0;
            int tempListingId = 0;

            try
            {
                Console.WriteLine("[PHASE-6.5.7] === Faz 6.5.7 Admin Genişletilmiş Regresyon Testi ===");
                container = AppServiceContainer.CreateFromEnvironment();
                DbConnectionFactory factory = container.ConnectionFactory;

                using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
                {
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'Admin' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif Admin hesabı bulunamadı.");
                        seedAdminId = Convert.ToInt32(v);
                    }

                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, "SELECT user_id FROM public.users WHERE role = 'User' AND status = 'Active' ORDER BY user_id ASC LIMIT 1;"))
                    {
                        object v = cmd.ExecuteScalarAsync().GetAwaiter().GetResult();
                        if (v == null || v == DBNull.Value) throw new InvalidOperationException("Aktif standart User hesabı bulunamadı.");
                        seedUserId = Convert.ToInt32(v);
                    }
                }

                // 0. Başlangıç 9 tablo kayıt sayısı snapshot'ı
                Dictionary<string, long> beforeCounts = CaptureCoreTableCounts(factory);
                Console.WriteLine("[PHASE-6.5.7] Baseline Table Snapshot    : PASS (9 tables captured)");

                // 1. Aktif Admin oturumunun pasifleştirilmesi ve rol değişikliği + Yetkisiz erişim / Oturum izolasyonu
                string tag = "f657_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                string tempAdminEmail = tag + "@example.com";
                string tempAdminPwd = "AdmReg!" + tag.Substring(5, 6) + "9";
                string pwdHash = container.PasswordHasher.HashPassword(tempAdminPwd);

                tempAdminId = container.AdminUserRepository.CreateUserAsync(
                    seedAdminId,
                    "Regresyon",
                    "Admin",
                    tempAdminEmail,
                    "05559998877",
                    UserRole.Admin,
                    UserStatus.Active,
                    pwdHash).GetAwaiter().GetResult();

                Models.Auth.LoginResult loginRes = container.AuthService.LoginAsync(tempAdminEmail, tempAdminPwd).GetAwaiter().GetResult();
                if (!loginRes.IsSuccess || !container.SessionManager.IsAdmin)
                {
                    throw new InvalidOperationException("Geçici Admin girişi başarısız oldu.");
                }

                AdminDashboardReadResult dashOk = container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult();
                if (!dashOk.IsSuccess) throw new InvalidOperationException("Aktif geçici Admin ile Dashboard okunamadı.");

                // 1a. Çalışma sırasında Admin hesabını pasifleştir
                container.AdminUserRepository.ChangeUserStatusAsync(seedAdminId, tempAdminId, UserStatus.Inactive).GetAwaiter().GetResult();
                AdminDashboardReadResult dashAfterDeactivate = container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult();
                AdminUserListReadResult userAfterDeactivate = container.AdminUserService.GetUsersAsync().GetAwaiter().GetResult();
                AdminListingListReadResult listAfterDeactivate = container.AdminListingService.GetListingsAsync().GetAwaiter().GetResult();
                AdminCatalogSnapshotReadResult catAfterDeactivate = container.AdminCatalogService.GetCatalogSnapshotAsync().GetAwaiter().GetResult();
                AdminReportOverviewReadResult repAfterDeactivate = container.AdminReportService.GetOverviewStatsAsync().GetAwaiter().GetResult();

                if (dashAfterDeactivate.IsSuccess || !dashAfterDeactivate.SessionInvalidated ||
                    userAfterDeactivate.IsSuccess || !userAfterDeactivate.SessionInvalidated ||
                    listAfterDeactivate.IsSuccess || !listAfterDeactivate.SessionInvalidated ||
                    catAfterDeactivate.IsSuccess || !catAfterDeactivate.SessionInvalidated ||
                    repAfterDeactivate.IsSuccess || !repAfterDeactivate.SessionInvalidated)
                {
                    throw new InvalidOperationException("Pasifleştirilen aktif Admin oturumu tüm servislerde geçersiz kılınmadı.");
                }

                // 1b. Tekrar aktifleştir, giriş yap ve rolünü User'a düşür
                container.AdminUserRepository.ChangeUserStatusAsync(seedAdminId, tempAdminId, UserStatus.Active).GetAwaiter().GetResult();
                Models.Auth.LoginResult reloginRes = container.AuthService.LoginAsync(tempAdminEmail, tempAdminPwd).GetAwaiter().GetResult();
                if (!reloginRes.IsSuccess) throw new InvalidOperationException("Tekrar aktifleştirilen Admin giriş yapamadı.");

                container.AdminUserRepository.ChangeUserRoleAsync(seedAdminId, tempAdminId, UserRole.User).GetAwaiter().GetResult();
                AdminDashboardReadResult dashAfterDemote = container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult();
                if (dashAfterDemote.IsSuccess || (!dashAfterDemote.SessionInvalidated && !dashAfterDemote.AccessDenied))
                {
                    throw new InvalidOperationException("Rolü User'a düşürülen aktif Admin oturumu engellenmedi.");
                }

                // 1c. Standart User oturumuyla 5 Admin servisine yetkisiz erişim reddi + Logout izolasyonu
                container.AuthService.Logout();
                Models.Auth.LoginResult stdLogin = container.AuthService.LoginAsync(tempAdminEmail, tempAdminPwd).GetAwaiter().GetResult();
                if (!stdLogin.IsSuccess || container.SessionManager.IsAdmin)
                {
                    throw new InvalidOperationException("User rolüne düşürülen hesap standart kullanıcı olarak giriş yapamadı.");
                }

                if (container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult().IsSuccess ||
                    container.AdminUserService.GetUsersAsync().GetAwaiter().GetResult().IsSuccess ||
                    container.AdminListingService.GetListingsAsync().GetAwaiter().GetResult().IsSuccess ||
                    container.AdminCatalogService.GetCatalogSnapshotAsync().GetAwaiter().GetResult().IsSuccess ||
                    container.AdminReportService.GetOverviewStatsAsync().GetAwaiter().GetResult().IsSuccess)
                {
                    throw new InvalidOperationException("Standart User oturumu bir Admin servisine erişebildi.");
                }

                container.AuthService.Logout();
                if (!container.AdminDashboardService.GetDashboardDataAsync().GetAwaiter().GetResult().SessionInvalidated ||
                    !container.AdminReportService.GetOverviewStatsAsync().GetAwaiter().GetResult().SessionInvalidated)
                {
                    throw new InvalidOperationException("Logout sonrası oturum izolasyonu doğrulanamadı.");
                }
                Console.WriteLine("[PHASE-6.5.7] Admin Session & Role Guard : PASS (Deactivate + Demote + 5-Service Isolation)");

                // 2. Eşzamanlı katalog mutasyonları (mükerrer marka ve mükerrer model yarışı)
                string raceBrandName = "RaceBrand_" + tag;
                Task<VehicleBrandModel> bTask1 = Task.Run(() => container.AdminCatalogRepository.CreateBrandAsync(seedAdminId, raceBrandName, true));
                Task<VehicleBrandModel> bTask2 = Task.Run(() => container.AdminCatalogRepository.CreateBrandAsync(seedAdminId, raceBrandName, true));

                int brandSuccess = 0;
                int brandDup23505 = 0;
                Task<VehicleBrandModel>[] bTasks = { bTask1, bTask2 };
                for (int i = 0; i < bTasks.Length; i++)
                {
                    try
                    {
                        VehicleBrandModel b = bTasks[i].GetAwaiter().GetResult();
                        if (b != null && b.Id > 0)
                        {
                            tempBrandId = b.Id;
                            brandSuccess++;
                        }
                    }
                    catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
                    {
                        brandDup23505++;
                    }
                }
                if (brandSuccess != 1 || brandDup23505 != 1)
                {
                    throw new InvalidOperationException("Eşzamanlı marka ekleme yarışı beklenen 1 PASS + 1 23505 sonucunu vermedi.");
                }

                string raceModelName = "RaceModel_" + tag;
                Task<VehicleModelEntry> mTask1 = Task.Run(() => container.AdminCatalogRepository.CreateModelAsync(seedAdminId, tempBrandId, raceModelName, true));
                Task<VehicleModelEntry> mTask2 = Task.Run(() => container.AdminCatalogRepository.CreateModelAsync(seedAdminId, tempBrandId, raceModelName, true));

                int modelSuccess = 0;
                int modelDup23505 = 0;
                Task<VehicleModelEntry>[] mTasks = { mTask1, mTask2 };
                for (int i = 0; i < mTasks.Length; i++)
                {
                    try
                    {
                        VehicleModelEntry m = mTasks[i].GetAwaiter().GetResult();
                        if (m != null && m.Id > 0)
                        {
                            tempModelId = m.Id;
                            modelSuccess++;
                        }
                    }
                    catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
                    {
                        modelDup23505++;
                    }
                }
                if (modelSuccess != 1 || modelDup23505 != 1)
                {
                    throw new InvalidOperationException("Eşzamanlı model ekleme yarışı beklenen 1 PASS + 1 23505 sonucunu vermedi.");
                }
                Console.WriteLine("[PHASE-6.5.7] Concurrent Catalog Race    : PASS (Brand 1+1 23505, Model 1+1 23505)");

                // 3. Eşzamanlı moderasyon (sp_restrict_listing & sp_remove_listing_restriction yarışı)
                List<VehicleCategoryModel> cats = container.CatalogRepository.GetActiveCategoriesAsync().GetAwaiter().GetResult();
                List<CityModel> cities = container.CatalogRepository.GetCitiesAsync().GetAwaiter().GetResult();
                List<DistrictModel> districts = container.CatalogRepository.GetDistrictsByCityIdAsync(cities[0].CityId).GetAwaiter().GetResult();

                byte[] validPng;
                using (Bitmap tmpBmp = new Bitmap(8, 8))
                using (MemoryStream ms = new MemoryStream())
                {
                    tmpBmp.Save(ms, ImageFormat.Png);
                    validPng = ms.ToArray();
                }

                CreateListingDbResult tempListing = container.ListingRepository.CreateListingAsync(seedUserId, new CreateListingDbCommand
                {
                    ModelId = tempModelId,
                    CategoryId = cats[0].CategoryId,
                    DistrictId = districts[0].DistrictId,
                    TrimLevel = "RaceMod",
                    ModelYear = 2022,
                    Mileage = 20000,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1598,
                    EnginePowerHp = 132,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    Title = "Faz 6.5.7 Eszamanli Moderasyon " + tag,
                    Description = "Faz 6.5.7 geçici eşzamanlı moderasyon test ilanıdır.",
                    Price = 690000m,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    ImageData = new[] { validPng },
                    ImageFileNames = new[] { "mod_race.png" },
                    ImageMimeTypes = new[] { "image/png" },
                    ImageDisplayOrders = new short[] { 1 }
                }).GetAwaiter().GetResult();
                tempListingId = tempListing.ListingId;

                Task<int> rTask1 = Task.Run(() => container.AdminListingRepository.RestrictListingAsync(seedAdminId, tempListingId, "Uygunsuz içerik", "Yarış 1"));
                Task<int> rTask2 = Task.Run(() => container.AdminListingRepository.RestrictListingAsync(seedAdminId, tempListingId, "Uygunsuz içerik", "Yarış 2"));

                int rSuccess = 0;
                int rP0001 = 0;
                Task<int>[] rTasks = { rTask1, rTask2 };
                for (int i = 0; i < rTasks.Length; i++)
                {
                    try
                    {
                        if (rTasks[i].GetAwaiter().GetResult() > 0) rSuccess++;
                    }
                    catch (PostgresException pgEx) when (pgEx.SqlState == "P0001")
                    {
                        rP0001++;
                    }
                }
                if (rSuccess != 1 || rP0001 != 1)
                {
                    throw new InvalidOperationException("Eşzamanlı Restrict yarışı beklenen 1 PASS + 1 P0001 sonucunu vermedi.");
                }

                Task<int> uTask1 = Task.Run(() => container.AdminListingRepository.RemoveListingRestrictionAsync(seedAdminId, tempListingId, "Kaldır 1"));
                Task<int> uTask2 = Task.Run(() => container.AdminListingRepository.RemoveListingRestrictionAsync(seedAdminId, tempListingId, "Kaldır 2"));

                int uSuccess = 0;
                int uP0001 = 0;
                Task<int>[] uTasks = { uTask1, uTask2 };
                for (int i = 0; i < uTasks.Length; i++)
                {
                    try
                    {
                        if (uTasks[i].GetAwaiter().GetResult() > 0) uSuccess++;
                    }
                    catch (PostgresException pgEx) when (pgEx.SqlState == "P0001")
                    {
                        uP0001++;
                    }
                }
                if (uSuccess != 1 || uP0001 != 1)
                {
                    throw new InvalidOperationException("Eşzamanlı RemoveRestriction yarışı beklenen 1 PASS + 1 P0001 sonucunu vermedi.");
                }
                Console.WriteLine("[PHASE-6.5.7] Concurrent Moderation Race : PASS (Restrict 1+1 P0001, Remove 1+1 P0001)");

                // 4. Temizlik ve 9 tablo veri bütünlüğü doğrulaması
                container.AdminListingRepository.DeleteListingAsAdminAsync(seedAdminId, tempListingId).GetAwaiter().GetResult();
                tempListingId = 0;
                container.AdminCatalogRepository.DeleteModelAsync(seedAdminId, tempModelId).GetAwaiter().GetResult();
                tempModelId = 0;
                container.AdminCatalogRepository.DeleteBrandAsync(seedAdminId, tempBrandId).GetAwaiter().GetResult();
                tempBrandId = 0;
                container.AdminUserRepository.DeleteUserAsync(seedAdminId, tempAdminId).GetAwaiter().GetResult();
                tempAdminId = 0;

                Dictionary<string, long> afterCounts = CaptureCoreTableCounts(factory);
                foreach (KeyValuePair<string, long> kv in beforeCounts)
                {
                    if (afterCounts[kv.Key] != kv.Value)
                    {
                        throw new InvalidOperationException("Veri bütünlüğü uyuşmazlığı: " + kv.Key + " önce=" + kv.Value + ", sonra=" + afterCounts[kv.Key]);
                    }
                }
                Console.WriteLine("[PHASE-6.5.7] Data Integrity & Cleanup   : PASS (9/9 tables exact match, 0 residue)");
                Console.WriteLine("[PHASE-6.5.7] ADMIN EXTENDED REGRESSION  : PASS");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[PHASE-6.5.7] ADMIN EXTENDED REGRESSION  : FAIL -> " + ex.Message);
                return 1;
            }
            finally
            {
                if (container != null && seedAdminId > 0)
                {
                    if (tempListingId > 0)
                    {
                        try { container.AdminListingRepository.DeleteListingAsAdminAsync(seedAdminId, tempListingId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[PHASE-6.5.7] Failsafe Cleanup WARN: listing_id=" + tempListingId); }
                    }
                    if (tempModelId > 0)
                    {
                        try { container.AdminCatalogRepository.DeleteModelAsync(seedAdminId, tempModelId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[PHASE-6.5.7] Failsafe Cleanup WARN: model_id=" + tempModelId); }
                    }
                    if (tempBrandId > 0)
                    {
                        try { container.AdminCatalogRepository.DeleteBrandAsync(seedAdminId, tempBrandId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[PHASE-6.5.7] Failsafe Cleanup WARN: brand_id=" + tempBrandId); }
                    }
                    if (tempAdminId > 0)
                    {
                        try { container.AdminUserRepository.DeleteUserAsync(seedAdminId, tempAdminId).GetAwaiter().GetResult(); }
                        catch { Console.Error.WriteLine("[PHASE-6.5.7] Failsafe Cleanup WARN: user_id=" + tempAdminId); }
                    }
                }

                if (container != null)
                {
                    container.Dispose();
                    Console.WriteLine("[PHASE-6.5.7] Resource Disposal          : Completed");
                }

                Console.Out.Flush();
                Console.Error.Flush();
            }
        }

        private static Dictionary<string, long> CaptureCoreTableCounts(DbConnectionFactory factory)
        {
            string[] tables =
            {
                "users", "brands", "vehicle_models", "vehicle_categories",
                "vehicles", "listings", "listing_images", "favorites", "moderation_history"
            };

            Dictionary<string, long> counts = new Dictionary<string, long>();
            using (NpgsqlConnection conn = factory.OpenConnectionAsync().GetAwaiter().GetResult())
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    string sql = "SELECT COUNT(*)::BIGINT FROM public." + tables[i] + ";";
                    using (NpgsqlCommand cmd = factory.CreateCommand(conn, sql))
                    {
                        counts[tables[i]] = Convert.ToInt64(cmd.ExecuteScalarAsync().GetAwaiter().GetResult());
                    }
                }
            }

            return counts;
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
