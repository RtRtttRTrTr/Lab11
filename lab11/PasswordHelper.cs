using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab11
{
    public static class PasswordHelper
    {
        public static string CreateSalt()
        {
            byte[] bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                byte[] data = Encoding.UTF8.GetBytes(salt + password);
                byte[] hash = sha.ComputeHash(data);
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }

        public static bool Verify(string password, string salt, string storedHash)
        {
            return string.Equals(Hash(password, salt), storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}