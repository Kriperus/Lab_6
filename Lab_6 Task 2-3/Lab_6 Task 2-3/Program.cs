namespace TimeNamespace
{
    using System;

    /// <summary>
    /// Главный класс программы для демонстрации работы класса Time.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        public static void Main()
        {
            TestConstructors();
            TestSubtractMinutes();
            TestUnaryOperators();
            TestConversionOperators();
            TestBinaryOperators();
            TestAdditionalScenarios();
        }

        /// <summary>
        /// Тестирует конструкторы класса Time.
        /// </summary>
        private static void TestConstructors()
        {
            Console.WriteLine("1.Тестирование конструкторов:");

            Time defaultTime = new Time();
            Console.WriteLine($"Конструктор по умолчанию: {defaultTime}");

            byte hours = ReadByte("Введите часы (0-23): ", 0, 23);
            byte minutes = ReadByte("Введите минуты (0-59): ", 0, 59);
            Time paramTime = new Time(hours, minutes);
            Console.WriteLine($"Конструктор с параметрами: {paramTime}");

            int totalMinutes = (hours * 60) + minutes;
            Time fromMinutesTime = new Time(totalMinutes);
            Console.WriteLine($"Конструктор из минут ({totalMinutes} мин): {fromMinutesTime}");

            Console.WriteLine();
        }

        /// <summary>
        /// Тестирует метод SubtractMinutes.
        /// </summary>
        private static void TestSubtractMinutes()
        {
            Console.WriteLine("2.Тестирование метода SubtractMinutes:");

            byte hours = ReadByte("Введите часы (0-23): ", 0, 23);
            byte minutes = ReadByte("Введите минуты (0-59): ", 0, 59);
            Time time = new Time(hours, minutes);

            Console.WriteLine($"Исходное время: {time}");
            uint minutesToSubtract = ReadUInt("Введите количество минут для вычитания: ");
            Time result = time.SubtractMinutes(minutesToSubtract);
            Console.WriteLine($"Результат вычитания {minutesToSubtract} минут: {result}");

            Console.WriteLine();
        }

        /// <summary>
        /// Тестирует унарные операторы.
        /// </summary>
        private static void TestUnaryOperators()
        {
            Console.WriteLine("3.Тестирование унарных операций:");

            byte hours = ReadByte("Введите часы (0-23): ", 0, 23);
            byte minutes = ReadByte("Введите минуты (0-59): ", 0, 59);
            Time time = new Time(hours, minutes);

            Console.WriteLine($"Исходное время: {time}");

            Time resetTime = !time;
            Console.WriteLine($"После операции ! (обнуление): {resetTime}");

            Time resetMinutesTime = --time;
            Console.WriteLine($"После операции -- (обнуление минут): {resetMinutesTime}");

            Console.WriteLine();
        }

        /// <summary>
        /// Тестирует операторы приведения.
        /// </summary>
        private static void TestConversionOperators()
        {
            Console.WriteLine("4.Тестирование операций приведения:");

            byte hours = ReadByte("Введите часы (0-23): ", 0, 23);
            byte minutes = ReadByte("Введите минуты (0-59): ", 0, 59);
            Time time = new Time(hours, minutes);

            Console.WriteLine($"Время: {time}");

            byte hoursOnly = time;
            Console.WriteLine($"Неявное приведение к byte (часы): {hoursOnly}");

            bool isNonZero = (bool)time;
            Console.WriteLine($"Явное приведение к bool (не равно нулю): {isNonZero}");

            Time zeroTime = new Time(0, 0);
            Console.WriteLine($"Нулевое время: {zeroTime}");
            bool isZeroNonZero = (bool)zeroTime;
            Console.WriteLine($"Явное приведение к bool для нулевого времени: {isZeroNonZero}");

            Console.WriteLine();
        }

        /// <summary>
        /// Тестирует бинарные операторы.
        /// </summary>
        private static void TestBinaryOperators()
        {
            Console.WriteLine("5.Тестирование бинарных операций:");

            byte hours1 = ReadByte("Введите часы для первого времени (0-23): ", 0, 23);
            byte minutes1 = ReadByte("Введите минуты для первого времени (0-59): ", 0, 59);
            Time time1 = new Time(hours1, minutes1);
            Console.WriteLine($"Время 1: {time1}");

            byte hours2 = ReadByte("Введите часы для второго времени (0-23): ", 0, 23);
            byte minutes2 = ReadByte("Введите минуты для второго времени (0-59): ", 0, 59);
            Time time2 = new Time(hours2, minutes2);
            Console.WriteLine($"Время 2: {time2}");

            Console.WriteLine($"time1 == time2: {time1 == time2}");
            Console.WriteLine($"time1 != time2: {time1 != time2}");

            Console.WriteLine();
        }

        /// <summary>
        /// Тестирует дополнительные сценарии.
        /// </summary>
        private static void TestAdditionalScenarios()
        {
            Console.WriteLine("6.Дополнительное тестирование:");

            byte hours = ReadByte("Введите часы (0-23): ", 0, 23);
            byte minutes = ReadByte("Введите минуты (0-59): ", 0, 59);
            Time time1 = new Time(hours, minutes);
            Console.WriteLine($"Исходное время: {time1}");

            Time time2 = new Time(time1.Hours, time1.Minutes);
            Console.WriteLine($"Копия времени: {time2}");
            Console.WriteLine($"time1 == time2: {time1 == time2}");
            Console.WriteLine($"time1 != time2: {time1 != time2}");

            Console.WriteLine();
        }

        /// <summary>
        /// Читает значение byte с проверкой диапазона.
        /// </summary>
        /// <param name="prompt">Приглашение для ввода.</param>
        /// <param name="minValue">Минимальное допустимое значение.</param>
        /// <param name="maxValue">Максимальное допустимое значение.</param>
        /// <returns>Введенное значение.</returns>
        private static byte ReadByte(string prompt, byte minValue, byte maxValue)
        {
            byte result;
            bool isValid;

            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                isValid = byte.TryParse(input, out result);

                if (!isValid)
                {
                    Console.WriteLine("Ошибка: Введите корректное число");
                    continue;
                }

                if (result < minValue || result > maxValue)
                {
                    Console.WriteLine($"Ошибка: Значение должно быть от {minValue} до {maxValue}");
                    isValid = false;
                }
            }
            while (!isValid);

            return result;
        }

        /// <summary>
        /// Читает значение uint с проверкой.
        /// </summary>
        /// <param name="prompt">Приглашение для ввода.</param>
        /// <returns>Введенное значение.</returns>
        private static uint ReadUInt(string prompt)
        {
            uint result;
            bool isValid;

            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                isValid = uint.TryParse(input, out result);

                if (!isValid)
                {
                    Console.WriteLine("Ошибка: Введите корректное положительное число");
                }
            }
            while (!isValid);

            return result;
        }
    }
}