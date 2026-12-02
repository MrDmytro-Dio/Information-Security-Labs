using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;

namespace Lab8_AuthAndRoles
{
    internal class Protector
    {
        private static readonly Dictionary<string, User> _users = new Dictionary<string, User>();
        private const int Iterations = 10000;

        public static User Register(string userName, string password, string[] roles = null)
        {
            if (_users.ContainsKey(userName))
            {
                throw new ArgumentException($"Користувач '{userName}' вже зареєстрований.");
            }

            byte[] saltBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            string saltText = Convert.ToBase64String(saltBytes);

            string hashedPassword = SaltAndHashPassword(password, saltBytes);

            var user = new User
            {
                Login = userName,
                PasswordHash = hashedPassword,
                Salt = saltText,
                Roles = roles ?? Array.Empty<string>()
            };

            _users.Add(userName, user);
            return user;
        }

        public static bool CheckPassword(string userName, string password)
        {
            if (!_users.ContainsKey(userName))
            {
                return false;
            }

            User user = _users[userName];
            byte[] saltBytes = Convert.FromBase64String(user.Salt);
            string computedHash = SaltAndHashPassword(password, saltBytes);

            return computedHash == user.PasswordHash;
        }

        public static bool LogIn(string userName, string password)
        {
            if (CheckPassword(userName, password))
            {
                var identity = new GenericIdentity(userName, "OIBAuth");
                var principal = new GenericPrincipal(identity, _users[userName].Roles);
                Thread.CurrentPrincipal = principal;
                return true;
            }

            return false;
        }

        public static void OnlyForAdminsFeature()
        {
            if (Thread.CurrentPrincipal == null)
            {
                throw new SecurityException("Користувач не автентифікований (Thread.CurrentPrincipal == null).");
            }

            if (!Thread.CurrentPrincipal.IsInRole("Admins"))
            {
                throw new SecurityException($"Користувач '{Thread.CurrentPrincipal.Identity.Name}' не належить до ролі Admins.");
            }

            Console.WriteLine($"[ДОСТУП НАДАНО] Вітаємо, {Thread.CurrentPrincipal.Identity.Name}! Ви маєте права адміністратора.");
        }

        private static string SaltAndHashPassword(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}