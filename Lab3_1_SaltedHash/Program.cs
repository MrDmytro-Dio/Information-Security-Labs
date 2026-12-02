using System;
using System.Text;

namespace Lab3_1_SaltedHash
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string password = "MyPassword2026";
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            byte[] salt1 = SaltedHash.GenerateSalt(32);
            byte[] salt2 = SaltedHash.GenerateSalt(32);

            byte[] hash1 = SaltedHash.HashPasswordWithSalt(passwordBytes, salt1);
            byte[] hash2 = SaltedHash.HashPasswordWithSalt(passwordBytes, salt2);

            Console.WriteLine("Пароль: " + password);
            Console.WriteLine();

            Console.WriteLine("Сіль 1: " + Convert.ToBase64String(salt1));
            Console.WriteLine("Хеш 1:  " + Convert.ToBase64String(hash1));
            Console.WriteLine();

            Console.WriteLine("Сіль 2: " + Convert.ToBase64String(salt2));
            Console.WriteLine("Хеш 2:  " + Convert.ToBase64String(hash2));

            Console.ReadLine();
        }
    }
}