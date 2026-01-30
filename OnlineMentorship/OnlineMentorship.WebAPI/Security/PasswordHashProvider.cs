using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace OnlineMentorship.WebApi.Security
{
    public class PasswordHashProvider
    {
        public static string GetSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            return Convert.ToBase64String(salt);
        }

        public static string GetHash(string password, string b64salt)
        {
            byte[] salt = Convert.FromBase64String(b64salt);

            byte[] hash =
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 100000,
                    numBytesRequested: 256 / 8);

            return Convert.ToBase64String(hash);
        }

        // stored format: "salt.hash"
        public static bool Verify(string password, string? storedSaltDotHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedSaltDotHash))
                return false;

            var parts = storedSaltDotHash.Split('.', 2);
            if (parts.Length != 2) return false;

            var salt = parts[0];
            var storedHash = parts[1];

            try
            {
                var computed = GetHash(password, salt);

                // fixed-time compare (base64 -> bytes)
                var a = Convert.FromBase64String(storedHash);
                var b = Convert.FromBase64String(computed);

                return CryptographicOperations.FixedTimeEquals(a, b);
            }
            catch
            {
                return false;
            }
        }
    }
}
