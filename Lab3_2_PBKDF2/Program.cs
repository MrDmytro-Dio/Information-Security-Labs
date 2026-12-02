using System;
using System.Diagnostics;
using System.Text;

namespace Lab3_2_PBKDF2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int variant = 17;

            string password = "MyPassword2026";
            byte[] salt = PBKDF2.GenerateSalt(32);

            int iterations = variant * 10000;
            int step = 50000;

            string[] algorithms = { "MD5", "SHA1", "SHA256", "SHA384", "SHA512" };

            Console.WriteLine("Варіант: " + variant);
            Console.WriteLine("Ітерації\tMD5 (мс)\tSHA1 (мс)\tSHA256 (мс)\tSHA384 (мс)\tSHA512 (мс)");

            for (int i = 0; i < 10; i++)
            {
                Console.Write(iterations + "\t\t");

                for (int j = 0; j < algorithms.Length; j++)
                {
                    try
                    {
                        Stopwatch sw = new Stopwatch();
                        sw.Start();

                        PBKDF2.HashPassword(password, salt, iterations, algorithms[j]);

                        sw.Stop();
                        Console.Write(sw.ElapsedMilliseconds + "\t\t");
                    }
                    catch
                    {
                        Console.Write("-\t\t");
                    }
                }

                Console.WriteLine();
                iterations = iterations + step;
            }

            Console.WriteLine("\nГотово! Натисніть Enter для виходу.");
            Console.ReadLine();
        }
    }
}