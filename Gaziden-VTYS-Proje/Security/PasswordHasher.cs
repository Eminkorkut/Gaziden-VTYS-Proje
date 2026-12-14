using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Gaziden_VTYS_Proje.Security
{
    /// <summary>
    /// .NET Framework 4.7.2 yerleşik kriptografi kütüphanesi ile PBKDF2-HMAC-SHA256 parola hashleme ve doğrulama.
    /// Format: pbkdf2-sha256$600000$&lt;base64-salt&gt;$&lt;base64-hash&gt;
    /// Parola içeriğine Trim veya karakter normalizasyonu uygulanmaz.
    /// </summary>
    public sealed class PasswordHasher
    {
        public const string AlgorithmId = "pbkdf2-sha256";
        public const int DefaultIterations = 600000;
        public const int MinAllowedIterations = 100000;
        public const int MaxAllowedIterations = 2000000;
        public const int SaltSizeBytes = 16;
        public const int HashSizeBytes = 32;

        private readonly int _iterations;

        public int Iterations
        {
            get { return _iterations; }
        }

        public PasswordHasher()
            : this(DefaultIterations)
        {
        }

        public PasswordHasher(int iterations)
        {
            if (iterations < MinAllowedIterations || iterations > MaxAllowedIterations)
            {
                throw new ArgumentOutOfRangeException(
                    "iterations",
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "İterasyon sayısı {0} ile {1} arasında olmalıdır.",
                        MinAllowedIterations,
                        MaxAllowedIterations));
            }

            _iterations = iterations;
        }

        /// <summary>
        /// Verilen parola için her çağrıda yeni kriptografik rastgele 16-byte salt ile PBKDF2-HMAC-SHA256 hash üretir.
        /// </summary>
        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Parola boş olamaz.", "password");
            }

            byte[] salt = new byte[SaltSizeBytes];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] derivedKey = DeriveKey(password, salt, _iterations, HashSizeBytes);
            try
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}${1}${2}${3}",
                    AlgorithmId,
                    _iterations,
                    Convert.ToBase64String(salt),
                    Convert.ToBase64String(derivedKey));
            }
            finally
            {
                Array.Clear(derivedKey, 0, derivedKey.Length);
            }
        }

        /// <summary>
        /// Parolayı saklanan hash dizesine karşı sabit zamanlı olarak doğrular.
        /// Bozuk format, geçersiz Base64, desteklenmeyen algoritma, geçersiz iterasyon veya Faz 4 seed placeholder'ı güvenli şekilde false döner.
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            int parsedIterations;
            byte[] salt;
            byte[] expectedHash;
            if (!TryParseStoredHash(storedHash, out parsedIterations, out salt, out expectedHash))
            {
                return false;
            }

            byte[] actualHash = DeriveKey(password, salt, parsedIterations, expectedHash.Length);
            try
            {
                return FixedTimeEquals(actualHash, expectedHash);
            }
            finally
            {
                Array.Clear(actualHash, 0, actualHash.Length);
                Array.Clear(expectedHash, 0, expectedHash.Length);
            }
        }

        /// <summary>
        /// Saklanan hash geçersizse veya mevcut iterasyon/parametre hedefinin altındaysa yeniden hash gerektiğini bildirir.
        /// </summary>
        public bool NeedsRehash(string storedHash)
        {
            int parsedIterations;
            byte[] salt;
            byte[] expectedHash;
            if (!TryParseStoredHash(storedHash, out parsedIterations, out salt, out expectedHash))
            {
                return true;
            }

            return parsedIterations < _iterations
                || salt.Length != SaltSizeBytes
                || expectedHash.Length != HashSizeBytes;
        }

        private static bool TryParseStoredHash(
            string storedHash,
            out int iterations,
            out byte[] salt,
            out byte[] expectedHash)
        {
            iterations = 0;
            salt = null;
            expectedHash = null;

            if (string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4)
            {
                return false;
            }

            if (!string.Equals(parts[0], AlgorithmId, StringComparison.Ordinal))
            {
                return false;
            }

            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations))
            {
                return false;
            }

            if (iterations < MinAllowedIterations || iterations > MaxAllowedIterations)
            {
                return false;
            }

            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                salt = null;
                expectedHash = null;
                return false;
            }

            if (salt.Length != SaltSizeBytes || expectedHash.Length != HashSizeBytes)
            {
                salt = null;
                expectedHash = null;
                return false;
            }

            return true;
        }

        private static byte[] DeriveKey(string password, byte[] salt, int iterations, int outputLength)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            try
            {
                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                    passwordBytes,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    return pbkdf2.GetBytes(outputLength);
                }
            }
            finally
            {
                Array.Clear(passwordBytes, 0, passwordBytes.Length);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null)
            {
                return false;
            }

            int diff = left.Length ^ right.Length;
            int minLength = left.Length < right.Length ? left.Length : right.Length;
            for (int i = 0; i < minLength; i++)
            {
                diff |= left[i] ^ right[i];
            }

            return diff == 0;
        }
    }
}
