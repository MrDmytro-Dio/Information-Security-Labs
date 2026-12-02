using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lab4_1_Encrypt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string solutionDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
            string workFolder = Path.Combine(solutionDir, "Lab4_Files");
            Directory.CreateDirectory(workFolder);

            string sourceFile = Path.Combine(workFolder, "text.txt");
            string encryptedFile = Path.Combine(workFolder, "text.dat");
            string keyFile = Path.Combine(workFolder, "text.key");


            string originalText = "Секретне повідомлення для перевірки шифру Вернама.";
            File.WriteAllText(sourceFile, originalText, Encoding.UTF8);


            byte[] dataBytes = File.ReadAllBytes(sourceFile);


            byte[] keyBytes = new byte[dataBytes.Length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(keyBytes);
            }

            byte[] encryptedBytes = new byte[dataBytes.Length];
            for (int i = 0; i < dataBytes.Length; i++)
            {
                encryptedBytes[i] = (byte)(dataBytes[i] ^ keyBytes[i]);
            }

            File.WriteAllBytes(encryptedFile, encryptedBytes);
            File.WriteAllBytes(keyFile, keyBytes);

            Console.WriteLine("=== Завдання 1: Шифрування файлу ===");
            Console.WriteLine($"Вхідний файл:       {sourceFile}");
            Console.WriteLine($"Зашифрований файл:  {encryptedFile}");
            Console.WriteLine($"Файл ключа:         {keyFile}");
            Console.WriteLine($"\nВихідний текст:     {originalText}");
            Console.WriteLine($"Шифротекст (Base64): {Convert.ToBase64String(encryptedBytes)}");

            Console.ReadKey();
        }
    }
}