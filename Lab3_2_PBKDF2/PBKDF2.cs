using System;
using System.Security.Cryptography;

namespace Lab3_2_PBKDF2
{
    class PBKDF2
    {

        public static byte[] GenerateSalt(int length)
        {
            byte[] salt = new byte[length];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return salt;
        }

        // Обчислення хешу PBKDF2 для обраного алгоритму та кількості ітерацій
        public static byte[] HashPassword(string password, byte[] salt, int iterations, string algorithmName)
        {
            HashAlgorithmName hashAlgorithm;
            int hashLength;

            switch (algorithmName)
            {
                case "MD5":
                    hashAlgorithm = HashAlgorithmName.MD5;
                    hashLength = 16;
                    break;
                case "SHA1":
                    hashAlgorithm = HashAlgorithmName.SHA1;
                    hashLength = 20;
                    break;
                case "SHA256":
                    hashAlgorithm = HashAlgorithmName.SHA256;
                    hashLength = 32;
                    break;
                case "SHA384":
                    hashAlgorithm = HashAlgorithmName.SHA384;
                    hashLength = 48;
                    break;
                case "SHA512":
                    hashAlgorithm = HashAlgorithmName.SHA512;
                    hashLength = 64;
                    break;
                default:
                    hashAlgorithm = HashAlgorithmName.SHA256;
                    hashLength = 32;
                    break;
            }

            using (var rfc2898 = new Rfc2898DeriveBytes(password, salt, iterations, hashAlgorithm))
            {
                return rfc2898.GetBytes(hashLength);
            }
        }
    }
}