using System;
using System.Globalization;
using System.IO;
using System.Text;
using Gaziden_VTYS_Proje.Models.Reports;

namespace Gaziden_VTYS_Proje.Helpers
{
    /// <summary>
    /// Mevcut ReportResult verisini UTF-8 BOM, RFC-4180 kaçış kuralları ve CSV formula injection korumasıyla dışa aktarır.
    /// </summary>
    public static class CsvExportHelper
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private const char Delimiter = ';';

        public static string BuildDefaultFileName(ReportResult result)
        {
            string slug = (result != null && !string.IsNullOrWhiteSpace(result.CodeSlug))
                ? result.CodeSlug
                : "rapor";
            DateTime ts = result != null ? result.GeneratedAt : DateTime.Now;
            return string.Format(CultureInfo.InvariantCulture, "gaziden_{0}_{1:yyyyMMdd}.csv", slug, ts);
        }

        public static string GenerateCsvContent(ReportResult result)
        {
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            StringBuilder sb = new StringBuilder();

            // Başlık satırı
            for (int c = 0; c < result.Columns.Count; c++)
            {
                if (c > 0) sb.Append(Delimiter);
                sb.Append(EscapeCsvField(result.Columns[c].Header ?? string.Empty, isTextField: true));
            }
            sb.AppendLine();

            // Veri satırları
            foreach (object[] row in result.Rows)
            {
                for (int c = 0; c < result.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(Delimiter);
                    object val = (row != null && c < row.Length) ? row[c] : null;
                    ReportColumn col = result.Columns[c];
                    sb.Append(FormatValueForCsv(val, col));
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static void ExportToFile(ReportResult result, string filePath)
        {
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", "filePath");
            }

            string content = GenerateCsvContent(result);
            UTF8Encoding utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            File.WriteAllText(filePath, content, utf8WithBom);
        }

        private static string FormatValueForCsv(object value, ReportColumn col)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            switch (col.Format)
            {
                case ReportColumnFormat.Integer:
                    return Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

                case ReportColumnFormat.Currency:
                    return Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString("0.00", CultureInfo.InvariantCulture);

                case ReportColumnFormat.Percentage:
                    return Convert.ToDouble(value, CultureInfo.InvariantCulture).ToString("0.0", CultureInfo.InvariantCulture);

                case ReportColumnFormat.Date:
                    if (value is DateTime)
                    {
                        return ((DateTime)value).ToString("dd.MM.yyyy", TrCulture);
                    }
                    return EscapeCsvField(value.ToString(), isTextField: true);

                case ReportColumnFormat.DateTime:
                    if (value is DateTime)
                    {
                        return ((DateTime)value).ToString("dd.MM.yyyy HH:mm", TrCulture);
                    }
                    return EscapeCsvField(value.ToString(), isTextField: true);

                default:
                    return EscapeCsvField(value.ToString(), isTextField: true);
            }
        }

        public static string EscapeCsvField(string raw, bool isTextField)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            string safe = raw;

            // CSV Formula Injection koruması (=, +, -, @, TAB, CR ile başlayan kullanıcı metinleri)
            if (isTextField && safe.Length > 0)
            {
                char first = safe[0];
                if (first == '=' || first == '+' || first == '-' || first == '@' || first == '\t' || first == '\r')
                {
                    safe = "'" + safe;
                }
            }

            bool needsQuotes =
                safe.IndexOf(Delimiter) >= 0 ||
                safe.IndexOf('"') >= 0 ||
                safe.IndexOf('\n') >= 0 ||
                safe.IndexOf('\r') >= 0;

            if (!needsQuotes)
            {
                return safe;
            }

            return "\"" + safe.Replace("\"", "\"\"") + "\"";
        }
    }
}
