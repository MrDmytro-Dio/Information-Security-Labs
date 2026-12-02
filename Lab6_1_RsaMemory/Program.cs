// Лаб6.  Асиметричне шифрування як засіб забезпечення конфіденційності інформації
using System;
using System.Text;

namespace Lab6_1_RsaMemory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string originalText = "Hello RSA! Ключі у пам'яті.";
            byte[] originalBytes = Encoding.UTF8.GetBytes(originalText);

            RsaInMemory.AssignNewKey();

            byte[] encryptedBytes = RsaInMemory.EncryptData(originalBytes);
            byte[] decryptedBytes = RsaInMemory.DecryptData(encryptedBytes);
            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine("=== RSA (Ключі у пам'яті) ===");
            Console.WriteLine($"Початковий текст : {originalText}");
            Console.WriteLine($"Зашифровано      : {Convert.ToBase64String(encryptedBytes)}");
            Console.WriteLine($"Розшифровано     : {decryptedText}");

            Console.ReadKey();
        }
    }
}