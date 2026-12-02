// Лаб7.  Електронні цифрові підписи
using System;
using System.IO;
using System.Text;

namespace Lab7_DigitalSignature
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string publicKeyPath = "public_key.xml";
            string documentText = "Договір №14 про виконання робіт. Сума: 10 000 грн.";
            byte[] documentBytes = Encoding.UTF8.GetBytes(documentText);

            DigitalSignatureHelper.GenerateKeys(publicKeyPath);

            byte[] signature = DigitalSignatureHelper.SignData(documentBytes);

            Console.WriteLine("=== Електронний цифровий підпис (RSA + SHA512) ===");
            Console.WriteLine($"Документ  : {documentText}");
            Console.WriteLine($"ЕЦП       : {Convert.ToBase64String(signature)}");

            bool isValid = DigitalSignatureHelper.VerifySignature(publicKeyPath, documentBytes, signature);
            Console.WriteLine($"Перевірка : {(isValid ? "Підпис вірний" : "Підпис невірний")}");

            DigitalSignatureHelper.DeleteKeyInCsp();
            if (File.Exists(publicKeyPath))
            {
                File.Delete(publicKeyPath);
            }

            Console.ReadKey();
        }
    }
}