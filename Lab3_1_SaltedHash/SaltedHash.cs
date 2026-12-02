using System;
using System.Security.Cryptography;

namespace Lab3_1_SaltedHash
{
    class SaltedHash
    {
    
        public static byte[] GenerateSalt(int length)
        {
            byte[] salt = new byte[length];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return salt;
        }

        
        private static byte[] Combine(byte[] password, byte[] salt)
        {
            byte[] result = new byte[password.Length + salt.Length];

            for (int i = 0; i < password.Length; i++)
            {
                result[i] = password[i];
            }

            for (int i = 0; i < salt.Length; i++)
            {
                result[password.Length + i] = salt[i];
            }

            return result;
        }

        public static byte[] HashPasswordWithSalt(byte[] password, byte[] salt)
        {
            byte[] combined = Combine(password, salt);

            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(combined);
            }
        }
    }
}