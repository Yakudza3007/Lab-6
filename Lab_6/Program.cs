using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    /// <summary>
    /// Главный класс программы, содержащий точку входа и методы тестирования.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входа в приложение. Отображает меню и обрабатывает выбор пользователя.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        private static void Main(string[] args)
        {
            Checked inputHandler = new Checked();
            bool isRunning = true;
            string userChoice = "";

            while (isRunning)
            {
                Console.WriteLine("\n0 - Выход");
                Console.WriteLine("1 - Задание 1 (Делегаты)");
                Console.WriteLine("2 - Задание 2 (Расширяющие методы)");
                Console.Write("Введите номер: ");
                userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "0":
                        isRunning = false;
                        break;
                    case "1":
                        TestBasicDelegate(inputHandler);
                        break;
                    case "2":
                        TestExtensionMethods(inputHandler);
                        break;
                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
        }

        /// <summary>
        /// Тестирует базовое создание и прямой вызов экземпляров делегата.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestBasicDelegate(Checked inputHandler)
        {
            int firstNumber = 0;
            int secondNumber = 0;
            Calculator.MathOperation addOperation = null;
            Calculator.MathOperation subtractOperation = null;
            Calculator.MathOperation multiplyOperation = null;

            firstNumber = inputHandler.ReadInt("Введите первое число: ");
            secondNumber = inputHandler.ReadInt("Введите второе число: ");

            addOperation = new Calculator.MathOperation(Calculator.Add);
            subtractOperation = new Calculator.MathOperation(Calculator.Subtract);
            multiplyOperation = new Calculator.MathOperation(Calculator.Multiply);

            Console.WriteLine($"\nСложение: {firstNumber} + {secondNumber} = {addOperation(firstNumber, secondNumber)}");
            Console.WriteLine($"Вычитание: {firstNumber} - {secondNumber} = {subtractOperation(firstNumber, secondNumber)}");
            Console.WriteLine($"Умножение: {firstNumber} * {secondNumber} = {multiplyOperation(firstNumber, secondNumber)}");
        }

        /// <summary>
        /// Тестирует расширяющие методы IsPalindrome и SumEven.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestExtensionMethods(Checked inputHandler)
        {
            string text = "";
            List<int> numbers = new List<int>();
            bool palindromeResult = false;
            int evenSum = 0;
            int count = 0;
            int index = 0;
            int currentNumber = 0;

            text = inputHandler.ReadString("Введите строку для проверки на палиндром: ");
            palindromeResult = text.IsPalindrome();

            Console.WriteLine($"\nСтрока \"{text}\" - палиндром: {palindromeResult}");

            count = inputHandler.ReadIntInRange("Введите количество чисел в списке: ", 1, 50);

            for (index = 0; index < count; index++)
            {
                currentNumber = inputHandler.ReadInt($"Число {index + 1}: ");
                numbers.Add(currentNumber);
            }

            evenSum = numbers.SumEven();

            Console.WriteLine($"\nСумма чётных чисел в списке: {evenSum}");
        }
    }
}