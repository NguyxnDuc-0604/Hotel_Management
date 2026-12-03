using System;
using System.Security.Cryptography;
using System.Text;

namespace HotelManagement.BUS
{
    public static class PasswordHelper
    {
        public static string HashPassword(string rawPassword)
        {
            if (string.IsNullOrEmpty(rawPassword))
                return string.Empty;

            using SHA256 sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool VerifyPassword(string rawPassword, string? storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(rawPassword))
                return false;

            if (storedHash.StartsWith("hash_of_", StringComparison.OrdinalIgnoreCase))
                return storedHash.Equals($"hash_of_{rawPassword}", StringComparison.Ordinal);

            string computedHash = HashPassword(rawPassword);
            return storedHash.Equals(computedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
