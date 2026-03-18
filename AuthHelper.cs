using System;
using System.Security.Cryptography;
using System.Text;

namespace CineKuma
{
    public static class AuthHelper
    {
        // Create a password hash using PBKDF2. Stored format: iterations:saltBase64:hashBase64
        public static string CreatePasswordHash(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));
            const int iterations = 10000;
            const int saltSize = 16;
            const int hashSize = 32;

            using (var rng = new RNGCryptoServiceProvider())
            {
                var salt = new byte[saltSize];
                rng.GetBytes(salt);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    var hash = pbkdf2.GetBytes(hashSize);
                    return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
                }
            }
        }

        // Verify a password against the stored hash
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (string.IsNullOrEmpty(storedHash)) return false;

            var parts = storedHash.Split(':');
            if (parts.Length != 3) return false;

            int iterations;
            if (!int.TryParse(parts[0], out iterations)) return false;

            var salt = Convert.FromBase64String(parts[1]);
            var hash = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                var testHash = pbkdf2.GetBytes(hash.Length);
                return AreEqual(hash, testHash);
            }
        }

        // Constant-time comparison to prevent timing attacks
        private static bool AreEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // Generate a random password containing letters, digits and symbols
        public static string GenerateRandomPassword(int length = 12)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-_=+";
            var sb = new StringBuilder(length);
            using (var rng = new RNGCryptoServiceProvider())
            {
                var buffer = new byte[4];
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(buffer);
                    uint num = BitConverter.ToUInt32(buffer, 0);
                    sb.Append(chars[(int)(num % (uint)chars.Length)]);
                }
            }
            return sb.ToString();
        }
    }
}
