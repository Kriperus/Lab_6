using System;

namespace OopTask
{
    public static class ConsoleHelper
    {
        public static bool ReadBoolFromConsole(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Ввод не может быть пустым. Попробуйте снова.");

                    continue;
                }

                input = input.Trim().ToLower();

                if (input == "да" || input == "true" || input == "1" || input == "yes" || input == "y")
                {
                    return true;
                }
                else if (input == "нет" || input == "false" || input == "0" || input == "no" || input == "n")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Ошибка: Введите 'да'/'нет', 'true'/'false' или '1'/'0'.");
                }
            }
        }

        public static int ReadIntFromConsole(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Ввод не может быть пустым.");

                    continue;
                }

                int result;

                if (int.TryParse(input.Trim(), out result))
                {
                    if (result >= min && result <= max)
                    {
                        return result;
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка: Число должно быть от {min} до {max}.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: Введите целое число.");
                }
            }
        }
    }
}