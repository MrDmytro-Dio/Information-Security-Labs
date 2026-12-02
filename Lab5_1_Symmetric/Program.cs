// Лаб5.  Забезпечення конфіденційності інформації з використанням симетричного шифрування
using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab5_1_Symmetric
{
    internal class Program
    {
        static byte[] GenerateRandomBytes(int length)
        {
            byte[] randomBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        static void TestAlgorithm(string name, SymmetricAlgorithm algorithm, int keySize, int ivSize, string text)
        {
            var cipher = new SymmetricCipher();

            byte[] key = GenerateRandomBytes(keySize);
            byte[] iv = GenerateRandomBytes(ivSize);

            byte[] originalBytes = Encoding.UTF8.GetBytes(text);
            byte[] encryptedBytes = cipher.Encrypt(algorithm, originalBytes, key, iv);
            byte[] decryptedBytes = cipher.Decrypt(algorithm, encryptedBytes, key, iv);

            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine($"=== {name} ===");
            Console.WriteLine($"Key (Base64): {Convert.ToBase64String(key)}");
            Console.WriteLine($"IV  (Base64): {Convert.ToBase64String(iv)}");
            Console.WriteLine($"Encrypted   : {Convert.ToBase64String(encryptedBytes)}");
            Console.WriteLine($"Decrypted   : {decryptedText}");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string originalText = "Hello World! Це секретне повідомлення.";
            Console.WriteLine($"Початковий текст: {originalText}\n");

            using (DES des = DES.Create())
            {
                TestAlgorithm("DES", des, 8, 8, originalText);
            }

            using (TripleDES tripleDes = TripleDES.Create())
            {
                TestAlgorithm("Triple-DES", tripleDes, 24, 8, originalText);
            }

            using (Aes aes = Aes.Create())
            {
                TestAlgorithm("AES", aes, 32, 16, originalText);
            }

            Console.ReadKey();
        }
    }
}