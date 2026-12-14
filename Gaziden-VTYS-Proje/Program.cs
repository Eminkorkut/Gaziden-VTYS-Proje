using System;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Services;

namespace Gaziden_VTYS_Proje
{
    internal static class Program
    {
        private const string SmokeTestArgument = "--db-smoke-test";

        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// --db-smoke-test argümanı verildiğinde WinForms açılmadan salt okunur PostgreSQL bağlantı testi çalıştırır.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (HasSmokeTestArgument(args))
            {
                return RunDatabaseSmokeTest();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
            return 0;
        }

        private static bool HasSmokeTestArgument(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], SmokeTestArgument, StringComparison.OrdinalIgnoreCase))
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

        private static void WriteCheckpoint(string message)
        {
            Console.WriteLine(message);
            Console.Out.Flush();
        }
    }
}
