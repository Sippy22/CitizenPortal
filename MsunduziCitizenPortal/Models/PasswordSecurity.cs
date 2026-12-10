using Microsoft.AspNetCore.Identity;
using MsunduziCitizenPortal.Models;

namespace MsunduziCitizenPortal.Services
{
    /// <summary>
    /// Passwords are stored as salted hashes (ASP.NET Core's PasswordHasher, PBKDF2),
    /// never as plain text.
    /// </summary>
    public static class PasswordSecurity
    {
        private static readonly PasswordHasher<User> Hasher = new();

        public static string Hash(User user, string password) => Hasher.HashPassword(user, password);

        /// <summary>
        /// Checks a sign-in attempt. Accounts created before hashing was added still have
        /// plain-text passwords: those are accepted once and flagged so the caller can
        /// replace them with a hash straight away.
        /// </summary>
        public static bool Verify(User user, string? stored, string provided, out bool needsUpgrade)
        {
            needsUpgrade = false;
            if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(provided))
                return false;

            if (!LooksHashed(stored))
            {
                // Old plain-text password
                needsUpgrade = stored == provided;
                return needsUpgrade;
            }

            var result = Hasher.VerifyHashedPassword(user, stored, provided);
            needsUpgrade = result == PasswordVerificationResult.SuccessRehashNeeded;
            return result != PasswordVerificationResult.Failed;
        }

        /// <summary>True when the value is a PasswordHasher (version 3) hash.</summary>
        public static bool LooksHashed(string value)
        {
            Span<byte> buffer = new byte[value.Length];
            return Convert.TryFromBase64String(value, buffer, out var length)
                   && length >= 61
                   && buffer[0] == 0x01;
        }
    }
}