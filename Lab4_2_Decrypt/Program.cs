using System;
using System.IO;
using System.Text;

namespace Lab4_2_Decrypt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string workFolder = @"C:\Users\13_4\Desktop\OIB_Labs_MiT21\Labs_OIB_MiT\Lab4_1_Encrypt\Lab4_Files";

            string encryptedFile = Path.Combine(workFolder, "text.dat");
            string keyFile = Path.Combine(workFolder, "text.key");
            string decryptedFile = Path.Combine(workFolder, "text_decrypted.txt");

            if (!File.Exists(encryptedFile) || !File.Exists(keyFile))
            {
                Console.WriteLine("Помилка: спочатку запустіть проєкт Lab4_1_Encrypt, щоб створити .dat файл та ключ!");
                Console.ReadKey();
                return;
            }


            byte[] encryptedBytes = File.ReadAllBytes(encryptedFile);
            byte[] keyBytes = File.ReadAllBytes(keyFile);


            byte[] decryptedBytes = new byte[encryptedBytes.Length];
            for (int i = 0; i < encryptedBytes.Length; i++)
            {
                decryptedBytes[i] = (byte)(encryptedBytes[i] ^ keyBytes[i]);
            }


            File.WriteAllBytes(decryptedFile, decryptedBytes);
            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine("=== Завдання 2: Розшифрування файлу ===");
            Console.WriteLine($"Прочитано файл:       {encryptedFile}");
            Console.WriteLine($"Розшифрований файл:   {decryptedFile}");
            Console.WriteLine($"\nВідновлений текст:    {decryptedText}");

            Console.ReadKey();
        }
    }
}