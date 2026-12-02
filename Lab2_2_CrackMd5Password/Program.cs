using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Guid targetGuid = new Guid("db93c299-351e-79f3-0bfc-a6424576a5a8");

        string foundUtf8 = null;
        string foundUtf16 = null;

        // Пошук для UTF-8
        Parallel.For(0, 100_000_000, (i, state) =>
        {
            if (foundUtf8 != null) return;

            string password = i.ToString("D8");
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
                if (new Guid(hash) == targetGuid)
                {
                    foundUtf8 = password;
                    state.Stop();
                }
            }
        });

        // Пошук для UTF-16LE (Encoding.Unicode)
        Parallel.For(0, 100_000_000, (i, state) =>
        {
            if (foundUtf16 != null) return;

            string password = i.ToString("D8");
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.Unicode.GetBytes(password));
                if (new Guid(hash) == targetGuid)
                {
                    foundUtf16 = password;
                    state.Stop();
                }
            }
        });

        Console.WriteLine("=== Результати пошуку ===");
        Console.WriteLine($"UTF-8:   {foundUtf8 ?? "не знайдено"}");
        Console.WriteLine($"UTF-16:  {foundUtf16 ?? "не знайдено"}");
    }
}