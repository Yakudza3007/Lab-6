using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Класс для безопасного ввода данных с консоли с проверкой типов и диапазонов.
    /// </summary>
    internal class Checked
    {
        /// <summary>
        /// Считывает целое число с консоли с повторным запросом при ошибке.
        /// </summary>
        /// <param name="prompt">Текст подсказки для пользователя.</param>
        /// <returns>Введенное целое число.</returns>
        public int ReadInt(string prompt)
        {
            string userInput = "";
            int result = 0;

            while (true)
            {
                Console.Write(prompt);
                userInput = Console.ReadLine();

                if (int.TryParse(userInput, out result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введите число.");
            }
        }

        /// <summary>
        /// Считывает целое число, находящееся в заданном диапазоне.
        /// </summary>
        /// <param name="prompt">Текст подсказки для пользователя.</param>
        /// <param name="minValue">Минимально допустимое значение.</param>
        /// <param name="maxValue">Максимально допустимое значение.</param>
        /// <returns>Введенное целое число в заданном диапазоне.</returns>
        public int ReadIntInRange(string prompt, int minValue, int maxValue)
        {
            int result = 0;

            while (true)
            {
                result = ReadInt(prompt);
                if (result >= minValue && result <= maxValue)
                {
                    return result;
                }
                Console.WriteLine($"Ошибка: введите от {minValue} до {maxValue}.");
            }
        }

        /// <summary>
        /// Считывает число с плавающей запятой с консоли.
        /// </summary>
        /// <param name="prompt">Текст подсказки для пользователя.</param>
        /// <returns>Введенное число типа double.</returns>
        public double ReadDouble(string prompt)
        {
            string userInput = "";
            double result = 0.0;

            while (true)
            {
                Console.Write(prompt);
                userInput = Console.ReadLine();

                if (double.TryParse(userInput, out result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введите число.");
            }
        }

        /// <summary>
        /// Считывает непустую строку с консоли.
        /// </summary>
        /// <param name="prompt">Текст подсказки для пользователя.</param>
        /// <returns>Введенная непустая строка.</returns>
        public string ReadString(string prompt)
        {
            string userInput = "";

            while (true)
            {
                Console.Write(prompt);
                userInput = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(userInput))
                {
                    return userInput;
                }

                Console.WriteLine("Ошибка: пустая строка.");
            }
        }
    }
}