using System;
using System.Security.Cryptography;

namespace Lab1_2_SecureRandom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var rng = RandomNumberGenerator.Create();

            // Спроба 1
            byte[] bytes1 = new byte[16];
            rng.GetBytes(bytes1);
            string text1 = Convert.ToBase64String(bytes1);

            // Спроба 2
            byte[] bytes2 = new byte[16];
            rng.GetBytes(bytes2);
            string text2 = Convert.ToBase64String(bytes2);

            // Спроба 3
            byte[] bytes3 = new byte[16];
            rng.GetBytes(bytes3);
            string text3 = Convert.ToBase64String(bytes3);

            Console.WriteLine("Спроба 1 (Base64): " + text1);
            Console.WriteLine("Спроба 2 (Base64): " + text2);
            Console.WriteLine("Спроба 3 (Base64): " + text3);

            
            Console.ReadKey();
        }
    }
}