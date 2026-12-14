using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Services;

namespace Gaziden_VTYS_Proje
{
    internal static class Program
    {
        private const string SmokeTestArgument = "--db-smoke-test";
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

        private static void WriteCheckpoint(string message)
        {
            Console.WriteLine(message);
            Console.Out.Flush();
        }
    }
}
