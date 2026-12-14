using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gaziden_VTYS_Proje.Helpers
{
    /// <summary>
    /// RegisterForm, ProfileControl ve InMemoryUserStore için ortak istemci tarafı kullanıcı doğrulama kurallarıdır.
    /// </summary>
    public static class UserValidationHelper
    {
        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex TurkishPhonePattern = new Regex(
            @"^(?:\+90|0)?5\d{9}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex PhoneSeparatorsPattern = new Regex(
            @"[\s\-\(\)]",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static bool IsValidPersonName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string trimmed = value.Trim();
            if (trimmed.Length == 0 || trimmed.Length > 50)
            {
                return false;
            }

            bool hasLetter = false;
            foreach (char ch in trimmed)
            {
                if (char.IsLetter(ch))
                {
                    hasLetter = true;
                }
                else if (ch == ' ' || ch == '-' || ch == '\'' || ch == '\u2019')
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }

            return hasLetter;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string trimmed = email.Trim();
            if (trimmed.Length > 254 || trimmed.Contains(".."))
            {
                return false;
            }

            foreach (char ch in trimmed)
            {
                if (ch == '\uFEFF' || ch == '\u200B' || char.IsControl(ch))
                {
                    return false;
                }

                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (category == UnicodeCategory.Format ||
                    category == UnicodeCategory.Control ||
                    category == UnicodeCategory.OtherNotAssigned ||
                    category == UnicodeCategory.PrivateUse ||
                    category == UnicodeCategory.Surrogate)
                {
                    return false;
                }
            }

            return EmailPattern.IsMatch(trimmed);
        }

        public static bool IsValidTurkishPhone(string rawPhone)
        {
            if (string.IsNullOrWhiteSpace(rawPhone))
            {
                return false;
            }

            string cleaned = PhoneSeparatorsPattern.Replace(rawPhone.Trim(), string.Empty);
            return TurkishPhonePattern.IsMatch(cleaned);
        }

        public static string NormalizeTurkishPhone(string rawPhone)
        {
            if (!IsValidTurkishPhone(rawPhone))
            {
                return (rawPhone ?? string.Empty).Trim();
            }

            string cleaned = PhoneSeparatorsPattern.Replace(rawPhone.Trim(), string.Empty);
            string digits10;
            if (cleaned.StartsWith("+90", StringComparison.Ordinal))
            {
                digits10 = cleaned.Substring(3);
            }
            else if (cleaned.StartsWith("0", StringComparison.Ordinal))
            {
                digits10 = cleaned.Substring(1);
            }
            else
            {
                digits10 = cleaned;
            }

            return string.Format(
                "0{0} {1} {2} {3}",
                digits10.Substring(0, 3),
                digits10.Substring(3, 3),
                digits10.Substring(6, 2),
                digits10.Substring(8, 2));
        }

        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return "Lütfen şifrenizi girin.";
            }

            if (password.Length < 8)
            {
                return "Şifre en az 8 karakter uzunluğunda olmalıdır.";
            }

            if (password.Length > 128)
            {
                return "Şifre en fazla 128 karakter uzunluğunda olmalıdır.";
            }

            if (!password.Any(char.IsUpper))
            {
                return "Şifre en az bir büyük harf içermelidir.";
            }

            if (!password.Any(char.IsLower))
            {
                return "Şifre en az bir küçük harf içermelidir.";
            }

            if (!password.Any(char.IsDigit))
            {
                return "Şifre en az bir rakam içermelidir.";
            }

            return null;
        }
    }
}
