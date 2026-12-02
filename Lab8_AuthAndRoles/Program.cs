using System;
using System.Text;

// Лаб8.  Автентифікація та авторизація користувачів
namespace Lab8_AuthAndRoles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Protector.Register("admin", "1111", new[] { "Admins", "Users" });
            Protector.Register("mod", "2222", new[] { "Moderators", "Users" });
            Protector.Register("user", "3333", new[] { "Users" });
            Protector.Register("guest", "4444", new[] { "Guests" });

            Console.WriteLine("Зареєстровані користувачі:");
            Console.WriteLine("1. admin (пароль: 1111) - роль: Admins, Users");
            Console.WriteLine("2. mod   (пароль: 2222) - роль: Moderators, Users");
            Console.WriteLine("3. user  (пароль: 3333) - роль: Users");
            Console.WriteLine("4. guest (пароль: 4444) - роль: Guests");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Введіть логін (або 'exit' для виходу): ");
                string login = Console.ReadLine();

                if (login == "exit")
                {
                    break;
                }

                Console.Write("Введіть пароль: ");
                string password = Console.ReadLine();

                if (!Protector.LogIn(login, password))
                {
                    Console.WriteLine("Помилка входу: невірний логін або пароль.\n");
                    continue;
                }

                Console.WriteLine($"Вхід виконано успішно! Користувач: {System.Threading.Thread.CurrentPrincipal.Identity.Name}");

                try
                {
                    Protector.OnlyForAdminsFeature();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Доступ заборонено: {ex.Message}");
                }

                Console.WriteLine();
            }
        }
    }
}