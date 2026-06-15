using System;
using System.Security.Cryptography;
using System.Text;

namespace ChangchunMetroGIS.Services
{
    public static class PasswordHasher
    {
        private const int Iterations = 10000;
        private const int SaltBytes = 32;
        private const int HashBytes = 32;

        public static void CreateHash(string password, out string hash, out string salt)
        {
            var saltBytes = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            using (var derive = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
            {
                hash = Convert.ToBase64String(derive.GetBytes(HashBytes));
                salt = Convert.ToBase64String(saltBytes);
            }
        }

        public static bool Verify(string password, string expectedHash, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using (var derive = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
            {
                var actual = Convert.ToBase64String(derive.GetBytes(HashBytes));
                return FixedTimeEquals(actual, expectedHash);
            }
        }

        private static bool FixedTimeEquals(string a, string b)
        {
            var ab = Encoding.UTF8.GetBytes(a ?? string.Empty);
            var bb = Encoding.UTF8.GetBytes(b ?? string.Empty);
            var diff = ab.Length ^ bb.Length;
            var len = Math.Min(ab.Length, bb.Length);
            for (var i = 0; i < len; i++)
            {
                diff |= ab[i] ^ bb[i];
            }
            return diff == 0;
        }
    }
}
