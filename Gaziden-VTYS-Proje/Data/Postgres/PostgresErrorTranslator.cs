using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using Npgsql;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    public enum DatabaseErrorCategory
    {
        Unknown = 0,
        ConcurrencyConflict = 1,
        UniqueViolation = 2,
        ForeignKeyViolation = 3,
        RestrictViolation = 4,
        CheckViolation = 5,
        NotNullViolation = 6,
        InsufficientPrivilege = 7,
        BusinessRuleViolation = 8,
        DeadlockDetected = 9,
        QueryCancelled = 10,
        ConnectionFailure = 11,
        Timeout = 12,
        UserCancelled = 13
    }

    public sealed class DatabaseErrorInfo
    {
        public DatabaseErrorCategory Category { get; private set; }
        public string SqlState { get; private set; }
        public string ConstraintName { get; private set; }
        public string UserMessage { get; private set; }
        public bool ShouldAutoRetry { get; private set; }

        public DatabaseErrorInfo(
            DatabaseErrorCategory category,
            string sqlState,
            string constraintName,
            string userMessage,
            bool shouldAutoRetry = false)
        {
            Category = category;
            SqlState = sqlState;
            ConstraintName = constraintName;
            UserMessage = userMessage;
            ShouldAutoRetry = shouldAutoRetry;
        }
    }

    /// <summary>
    /// PostgreSQL / Npgsql hatalarını güvenli, kullanıcı dostu Türkçe mesajlara ve kategorilere çevirir.
    /// Ham bağlantı bilgisi, parola, SQL parametreleri veya stack trace asla kullanıcı mesajına taşınmaz.
    /// </summary>
    public static class PostgresErrorTranslator
    {
        private static readonly Dictionary<string, string> KnownConstraintMessages =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "uidx_users_email_lower", "Bu e-posta adresi zaten başka bir hesap tarafından kullanılmaktadır." },
                { "uidx_brands_name_tr_norm", "Bu marka adı katalogda zaten mevcuttur." },
                { "uidx_vehicle_models_brand_name_tr_norm", "Seçilen marka altında bu model adı zaten mevcuttur." },
                { "uidx_vehicle_categories_name_tr_norm", "Bu taşıt kategorisi zaten mevcuttur." },
                { "uidx_cities_name_tr_norm", "Bu şehir adı zaten kayıtlıdır." },
                { "uq_cities_plate_code", "Bu plaka kodu başka bir şehir için zaten kayıtlıdır." },
                { "uidx_districts_city_name_tr_norm", "Seçilen şehir altında bu ilçe adı zaten kayıtlıdır." },
                { "uq_listings_vehicle_id", "Bu taşıt kaydı zaten başka bir ilana bağlıdır." },
                { "uq_listing_images_listing_order", "Aynı fotoğraf sıra numarası bir ilanda yalnızca bir kez kullanılabilir." },
                { "pk_favorites", "Bu ilan zaten favorilerinizde bulunmaktadır." },

                { "fk_vehicle_models_brand", "Bu markaya bağlı modeller bulunduğu için marka silinemiyor." },
                { "fk_vehicles_model", "Bu model mevcut ilanlarda kullanıldığı için silinemiyor." },
                { "fk_vehicles_category", "Bu kategori mevcut taşıtlarda kullanıldığı için silinemiyor." },
                { "fk_districts_city", "Bu şehre bağlı ilçeler bulunduğu için şehir silinemiyor." },
                { "fk_listings_owner", "Bu kullanıcıya ait ilanlar bulunduğu için hesap silinemiyor. Hesabı pasifleştirebilirsiniz." },
                { "fk_listings_vehicle", "Bu taşıt kaydı bir ilana bağlı olduğu için doğrudan silinemiyor." },
                { "fk_listings_district", "Bu ilçeye bağlı ilanlar bulunduğu için ilçe silinemiyor." },
                { "fk_moderation_history_admin", "Moderasyon geçmişi bulunan yönetici hesabı silinemiyor. Hesabı pasifleştirebilirsiniz." },

                { "chk_listings_price", "İlan fiyatı 0 TL'den büyük ve en fazla 100.000.000 TL olmalıdır." },
                { "chk_listings_title_length", "İlan başlığı 10 ile 150 karakter arasında olmalıdır." },
                { "chk_listings_description_length", "İlan açıklaması 20 ile 5.000 karakter arasında olmalıdır." },
                { "chk_listings_sold_at_consistency", "Satıldı durumu ile satış tarihi tutarlı değildir." },
                { "chk_vehicles_mileage", "Kilometre değeri 0 ile 2.000.000 arasında olmalıdır." },
                { "chk_vehicles_engine_displacement", "Motor hacmi belirtildiyse 600 ile 8.000 cc arasında olmalıdır." },
                { "chk_vehicles_electric_displacement", "Elektrikli araçlarda motor hacmi boş bırakılmalıdır." },
                { "chk_vehicles_engine_power", "Motor gücü belirtildiyse 40 ile 1.500 HP arasında olmalıdır." },
                { "chk_listing_images_data_size", "Fotoğraf boyutu 0 bayttan büyük ve en fazla 10 MiB olmalıdır." },
                { "chk_listing_images_mime_type", "Yalnızca JPEG veya PNG biçimindeki fotoğraflar desteklenir." },
                { "chk_listing_images_display_order", "Fotoğraf sıra numarası 1 ile 10 arasında olmalıdır." },
                { "chk_moderation_history_other_note", "'Diğer' moderasyon nedeni seçildiğinde açıklama girilmesi zorunludur." },
                { "chk_users_phone_format", "Lütfen geçerli bir Türkiye cep telefonu numarası girin." }
            };

        public static DatabaseErrorInfo Translate(Exception exception)
        {
            if (exception == null)
            {
                return new DatabaseErrorInfo(
                    DatabaseErrorCategory.Unknown,
                    null,
                    null,
                    "Beklenmeyen bir işlem hatası oluştu.");
            }

            // AggregateException içindeki asıl hatayı çıkar
            AggregateException agg = exception as AggregateException;
            if (agg != null && agg.InnerExceptions.Count > 0)
            {
                return Translate(agg.Flatten().InnerExceptions[0]);
            }

            // 1. PostgreSQL sunucu kaynaklı PostgresException
            PostgresException pgEx = FindException<PostgresException>(exception);
            if (pgEx != null)
            {
                return TranslateSqlState(pgEx.SqlState, pgEx.ConstraintName, pgEx.MessageText);
            }

            // 2. Kullanıcı iptali vs zaman aşımı ayrımı
            if (exception is OperationCanceledException)
            {
                if (IsTimeoutRelated(exception))
                {
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.Timeout,
                        null,
                        null,
                        "Veri tabanı işlemi zaman aşımına uğradı. Lütfen tekrar deneyin.");
                }

                return new DatabaseErrorInfo(
                    DatabaseErrorCategory.UserCancelled,
                    null,
                    null,
                    "İşlem kullanıcı tarafından iptal edildi.");
            }

            if (exception is TimeoutException || IsTimeoutRelated(exception))
            {
                return new DatabaseErrorInfo(
                    DatabaseErrorCategory.Timeout,
                    null,
                    null,
                    "Veri tabanı işlemi zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }

            // 3. Npgsql veya ağ/soket bağlantı hataları
            NpgsqlException npgsqlEx = FindException<NpgsqlException>(exception);
            if (npgsqlEx != null || FindException<SocketException>(exception) != null)
            {
                return new DatabaseErrorInfo(
                    DatabaseErrorCategory.ConnectionFailure,
                    null,
                    null,
                    "Veri tabanı sunucusuna bağlanılamadı. Sunucu durumunu ve bağlantı ayarlarını kontrol edin.");
            }

            return new DatabaseErrorInfo(
                DatabaseErrorCategory.Unknown,
                null,
                null,
                "İşlem sırasında beklenmeyen bir veri tabanı hatası oluştu.");
        }

        /// <summary>
        /// Doğrudan SQLSTATE, kısıt adı ve sunucu mesajından sınıflandırma üretir (bağımsız test edilebilir).
        /// </summary>
        public static DatabaseErrorInfo TranslateSqlState(string sqlState, string constraintName, string messageText)
        {
            string knownMessage = null;
            bool hasKnownConstraint = !string.IsNullOrWhiteSpace(constraintName) &&
                                      KnownConstraintMessages.TryGetValue(constraintName, out knownMessage);
            if (!hasKnownConstraint)
            {
                knownMessage = null;
            }

            switch (sqlState)
            {
                case "40001":
                    // 40001 optimistic concurrency çakışması otomatik retry edilmez
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.ConcurrencyConflict,
                        sqlState,
                        constraintName,
                        "Bu kayıt siz düzenlerken başka bir oturum tarafından güncellenmiş. Lütfen güncel verileri yenileyip değişikliklerinizi tekrar kontrol edin.",
                        shouldAutoRetry: false);

                case "23505":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.UniqueViolation,
                        sqlState,
                        constraintName,
                        knownMessage ?? "Bu kayıt sistemde zaten mevcut (benzersizlik kuralı ihlali).");

                case "23001":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.RestrictViolation,
                        sqlState,
                        constraintName,
                        knownMessage ?? "Bu kayıt ilişkili başka kayıtlar tarafından kullanıldığı için silinemiyor.");

                case "23503":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.ForeignKeyViolation,
                        sqlState,
                        constraintName,
                        knownMessage ?? "Seçilen ilişkili kayıt bulunamadı veya silinmiş. Lütfen ekranı yenileyin.");

                case "23514":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.CheckViolation,
                        sqlState,
                        constraintName,
                        knownMessage ?? "Girilen veriler sistem doğrulama kurallarına uygun değil.");

                case "23502":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.NotNullViolation,
                        sqlState,
                        constraintName,
                        "Zorunlu bir alan boş bırakılamaz.");

                case "42501":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.InsufficientPrivilege,
                        sqlState,
                        constraintName,
                        "Bu işlemi gerçekleştirmek için yeterli yetkiniz bulunmamaktadır.");

                case "P0001":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.BusinessRuleViolation,
                        sqlState,
                        constraintName,
                        SanitizeBusinessMessage(messageText));

                case "40P01":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.DeadlockDetected,
                        sqlState,
                        constraintName,
                        "Eşzamanlı işlem çakışması (deadlock) tespit edildi. Lütfen işlemi tekrar deneyin.",
                        shouldAutoRetry: false);

                case "57014":
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.QueryCancelled,
                        sqlState,
                        constraintName,
                        "Sorgu iptal edildi veya zaman aşımına uğradı.");

                default:
                    return new DatabaseErrorInfo(
                        DatabaseErrorCategory.Unknown,
                        sqlState,
                        constraintName,
                        "Veri tabanı işlemi tamamlanamadı. Lütfen daha sonra tekrar deneyin.");
            }
        }

        private static string SanitizeBusinessMessage(string messageText)
        {
            if (string.IsNullOrWhiteSpace(messageText))
            {
                return "İş kuralı doğrulaması nedeniyle işlem reddedildi.";
            }

            // Yalnızca ilk satırı al (olası teknik detay/CONTEXT satırlarını dışla)
            string firstLine = messageText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
            if (firstLine.Length > 260)
            {
                firstLine = firstLine.Substring(0, 260) + "...";
            }

            return firstLine;
        }

        private static bool IsTimeoutRelated(Exception ex)
        {
            Exception cur = ex;
            while (cur != null)
            {
                if (cur is TimeoutException)
                {
                    return true;
                }

                SocketException sock = cur as SocketException;
                if (sock != null && sock.SocketErrorCode == SocketError.TimedOut)
                {
                    return true;
                }

                if (cur.Message != null &&
                    (cur.Message.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     cur.Message.IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    return true;
                }

                cur = cur.InnerException;
            }

            return false;
        }

        private static T FindException<T>(Exception ex) where T : Exception
        {
            Exception cur = ex;
            while (cur != null)
            {
                T match = cur as T;
                if (match != null)
                {
                    return match;
                }

                cur = cur.InnerException;
            }

            return null;
        }
    }
}
