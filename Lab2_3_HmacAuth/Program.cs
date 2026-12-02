using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab2_3_HmacAuth
{
    internal class Program
    {
        static byte[] ComputeHmacSha256(byte[] toBeHashed, byte[] key)
        {
            using (var hmac = new HMACSHA256(key))
            {
                return hmac.ComputeHash(toBeHashed);
            }
        }

        static bool VerifyMessage(string message, byte[] key, string receivedHmacBase64)
        {
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);
            byte[] calculatedHmac = ComputeHmacSha256(messageBytes, key);
            string calculatedHmacBase64 = Convert.ToBase64String(calculatedHmac);

            return calculatedHmacBase64 == receivedHmacBase64;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string message = "Важливе повідомлення для перевірки автентичності";
            byte[] secretKey = Encoding.UTF8.GetBytes("MySecretKey123");

            byte[] hmacBytes = ComputeHmacSha256(Encoding.UTF8.GetBytes(message), secretKey);
            string hmacBase64 = Convert.ToBase64String(hmacBytes);

            Console.WriteLine("Повідомлення: " + message);
            Console.WriteLine("HMAC (Base64): " + hmacBase64);

            bool isValidOriginal = VerifyMessage(message, secretKey, hmacBase64);
            Console.WriteLine("Перевірка автентичності оригінального повідомлення: " + isValidOriginal);

            string modifiedMessage = "Важливе повідомлення для перевірки автентичності!";
            bool isValidModified = VerifyMessage(modifiedMessage, secretKey, hmacBase64);
            Console.WriteLine("Перевірка автентичності зміненого повідомлення: " + isValidModified);

            byte[] wrongKey = Encoding.UTF8.GetBytes("WrongKey999");
            bool isValidWrongKey = VerifyMessage(message, wrongKey, hmacBase64);
            Console.WriteLine("Перевірка автентичності з іншим ключем: " + isValidWrongKey);

            Console.ReadKey();
        }
    }
}