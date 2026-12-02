using System;
using System.Text;

namespace Lab6_2_RsaContainer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string originalText = "Повідомлення, зашифроване через контейнер CSP.";
            byte[] originalBytes = Encoding.UTF8.GetBytes(originalText);

            RsaWithCsp.AssignNewKey();

            byte[] encryptedBytes = RsaWithCsp.EncryptData(originalBytes);
            byte[] decryptedBytes = RsaWithCsp.DecryptData(encryptedBytes);
            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine("=== RSA (Ключі у контейнері CSP) ===");
            Console.WriteLine($"Початковий текст : {originalText}");
            Console.WriteLine($"Зашифровано      : {Convert.ToBase64String(encryptedBytes)}");
            Console.WriteLine($"Розшифровано     : {decryptedText}");

            RsaWithCsp.DeleteKeyInCsp();

            Console.ReadKey();
        }
    }
}