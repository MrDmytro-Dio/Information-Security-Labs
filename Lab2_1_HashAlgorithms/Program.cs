using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab2_1_HashAlgorithms
{
    internal class Program
    {
        static byte[] ComputeMd5(byte[] data)
        {
            using (var md5 = MD5.Create())
            {
                return md5.ComputeHash(data);
            }
        }

        static byte[] ComputeSha1(byte[] data)
        {
            using (var sha1 = SHA1.Create())
            {
                return sha1.ComputeHash(data);
            }
        }

        static byte[] ComputeSha256(byte[] data)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(data);
            }
        }

        static byte[] ComputeSha384(byte[] data)
        {
            using (var sha384 = SHA384.Create())
            {
                return sha384.ComputeHash(data);
            }
        }

        static byte[] ComputeSha512(byte[] data)
        {
            using (var sha512 = SHA512.Create())
            {
                return sha512.ComputeHash(data);
            }
        }

        static void PrintHashes(string title, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);

            byte[] md5Hash = ComputeMd5(data);
            byte[] sha1Hash = ComputeSha1(data);
            byte[] sha256Hash = ComputeSha256(data);
            byte[] sha384Hash = ComputeSha384(data);
            byte[] sha512Hash = ComputeSha512(data);

            Guid md5Guid = new Guid(md5Hash);

            Console.WriteLine(title + ": \"" + text + "\"");
            Console.WriteLine("MD5    (" + md5Hash.Length + " байт): " + Convert.ToBase64String(md5Hash));
            Console.WriteLine("MD5 GUID:      " + md5Guid);
            Console.WriteLine("SHA1   (" + sha1Hash.Length + " байт): " + Convert.ToBase64String(sha1Hash));
            Console.WriteLine("SHA256 (" + sha256Hash.Length + " байт): " + Convert.ToBase64String(sha256Hash));
            Console.WriteLine("SHA384 (" + sha384Hash.Length + " байт): " + Convert.ToBase64String(sha384Hash));
            Console.WriteLine("SHA512 (" + sha512Hash.Length + " байт): " + Convert.ToBase64String(sha512Hash));
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string str1 = "Hello World!";
            string str2 = "Hello World!";
            string str3 = "hello World!";

            PrintHashes("Рядок 1", str1);
            PrintHashes("Рядок 2", str2);
            PrintHashes("Рядок 3", str3);

            Guid guid1 = new Guid(ComputeMd5(Encoding.UTF8.GetBytes(str1)));
            Guid guid2 = new Guid(ComputeMd5(Encoding.UTF8.GetBytes(str2)));
            Guid guid3 = new Guid(ComputeMd5(Encoding.UTF8.GetBytes(str3)));

            Console.WriteLine("Порівняння GUID (Рядок 1 == Рядок 2): " + (guid1 == guid2));
            Console.WriteLine("Порівняння GUID (Рядок 1 == Рядок 3): " + (guid1 == guid3));

            Console.ReadKey();
        }
    }
}