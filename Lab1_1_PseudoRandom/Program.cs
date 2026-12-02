using System;

namespace Lab1_1_PseudoRandom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Random rnd1 = new Random(1234);
            Random rnd2 = new Random(1234);
            Random rnd3 = new Random(5678);

            Console.WriteLine("Послідовність 1 (seed = 1234):");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(rnd1.Next(1, 101) + " ");
            }

            Console.WriteLine("\n\nПослідовність 2 (seed = 1234):");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(rnd2.Next(1, 101) + " ");
            }

            Console.WriteLine("\n\nПослідовність 3 (seed = 5678):");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(rnd3.Next(1, 101) + " ");
            }

            Console.ReadKey();
        }
    }
}