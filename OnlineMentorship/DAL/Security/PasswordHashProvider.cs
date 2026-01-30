// DAL/Security/PasswordHashProvider.cs
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Security.Cryptography;


namespace DAL.Security
{
    // Lozinka se sprema kao "saltBase64:hashBase64" u NVARCHAR(MAX) koloni Lozinka.
    // Format je stabilan i omogućava salting bez promjene sheme baze.
    public class PasswordHashProvider
    {
        public static string GetSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            return Convert.ToBase64String(salt);
        }


        public static string GetHash(string password, string b64Salt)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Password is required.");


            if (string.IsNullOrWhiteSpace(b64Salt))
                throw new InvalidOperationException("Salt is required.");


            byte[] salt = Convert.FromBase64String(b64Salt);


            byte[] hash = KeyDerivation.Pbkdf2(
            password: password,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 100000,
            numBytesRequested: 256 / 8);


            return Convert.ToBase64String(hash);
        }


        public static string Pack(string b64Salt, string b64Hash)
        {
            if (string.IsNullOrWhiteSpace(b64Salt))
                throw new InvalidOperationException("Salt is required.");
            if (string.IsNullOrWhiteSpace(b64Hash))
                throw new InvalidOperationException("Hash is required.");


            return $"{b64Salt}:{b64Hash}";
        }


        public static (string Salt, string Hash) Unpack(string packed)
        {
            if (string.IsNullOrWhiteSpace(packed))
                throw new InvalidOperationException("Password hash is missing.");


            var parts = packed.Split(':', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
                throw new InvalidOperationException("Password hash format is invalid.");


            return (parts[0], parts[1]);
        }
    }
}