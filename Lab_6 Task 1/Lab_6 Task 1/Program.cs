using System;

namespace OopTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            TestUserAccess();
            TestSecureUserAccess();
        }

        private static void TestUserAccess()
        {

            Console.WriteLine("Введите данные для первого объекта UserAccess:");

            bool admin = ConsoleHelper.ReadBoolFromConsole("  Права администратора (да/нет): ");
            bool active = ConsoleHelper.ReadBoolFromConsole("  Аккаунт активен (да/нет): ");

            UserAccess user = new UserAccess(admin, active);

            Console.WriteLine("\n[Создан объект user]");
            Console.WriteLine("  " + user.ToString());
            Console.WriteLine("  " + user.GetNegation());
            Console.WriteLine("  Полный доступ: " + user.HasFullAccess());

            Console.WriteLine("\n[Тест конструктора копирования UserAccess]");

            UserAccess userCopy = new UserAccess(user);

            Console.WriteLine("  Создана копия userCopy: " + userCopy.ToString());
            Console.WriteLine("  Изменяем права у копии на true...");

            userCopy.HasAdminRights = true;

            Console.WriteLine("  Оригинал user: " + user.ToString());
            Console.WriteLine("  Копия userCopy: " + userCopy.ToString());

            bool isIndependent = user.HasAdminRights != userCopy.HasAdminRights;

            Console.WriteLine("  Копия независима от оригинала: " + isIndependent);

            Console.WriteLine("\n[Тест конструктора по умолчанию UserAccess]");

            UserAccess userDefault = new UserAccess();

            Console.WriteLine("  userDefault: " + userDefault.ToString());
        }

        private static void TestSecureUserAccess()
        {
            Console.WriteLine("Введите данные для объекта SecureUserAccess:");

            bool admin = ConsoleHelper.ReadBoolFromConsole("  Права администратора (да/нет): ");
            bool active = ConsoleHelper.ReadBoolFromConsole("  Аккаунт активен (да/нет): ");
            bool twoFactor = ConsoleHelper.ReadBoolFromConsole("  Двухфакторная аутентификация включена (да/нет): ");

            SecureUserAccess secure = new SecureUserAccess(admin, active, twoFactor);

            Console.WriteLine("\n[Создан объект secure]");
            Console.WriteLine("  " + secure.ToString());
            Console.WriteLine("  Полный защищённый доступ: " + secure.HasFullAccess());
            Console.WriteLine("  Статус безопасности: " + secure.GetSecurityStatus());
            Console.WriteLine("  Можно включить 2FA: " + secure.CanEnableTwoFactor());

            Console.WriteLine("\n[Тест метода ToggleTwoFactor]");
            Console.WriteLine("  Состояние 2FA до переключения: " + secure.IsTwoFactorEnabled);

            bool toggleResult = secure.ToggleTwoFactor();

            Console.WriteLine("  Состояние 2FA после переключения: " + secure.IsTwoFactorEnabled);
            Console.WriteLine("  Новый статус безопасности: " + secure.GetSecurityStatus());

            Console.WriteLine("\n[Тест конструктора копирования SecureUserAccess]");

            SecureUserAccess secureCopy = new SecureUserAccess(secure);

            Console.WriteLine("  Копия secureCopy: " + secureCopy.ToString());
            Console.WriteLine("  Полный доступ копии: " + secureCopy.HasFullAccess());
            Console.WriteLine("  Изменяем 2FA у копии...");

            secureCopy.ToggleTwoFactor();

            Console.WriteLine("  Оригинал secure: " + secure.ToString());
            Console.WriteLine("  Копия secureCopy: " + secureCopy.ToString());

            bool isIndependent = secure.IsTwoFactorEnabled != secureCopy.IsTwoFactorEnabled;

            Console.WriteLine("  Копия независима от оригинала: " + isIndependent);

            Console.WriteLine("\n[Тест конструктора по умолчанию SecureUserAccess]");

            SecureUserAccess secureDefault = new SecureUserAccess();

            Console.WriteLine("  secureDefault: " + secureDefault.ToString());
            Console.WriteLine("  Статус безопасности по умолчанию: " + secureDefault.GetSecurityStatus());
        }
    }
}