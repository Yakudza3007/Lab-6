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
                Console.WriteLine("3 - Задание 3 (Анонимные типы)");
                Console.WriteLine("4 - Задание 4 (Кот)");
                Console.WriteLine("5 - Задание 5 (Дроби)");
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
                    case "3":
                        TestAnonymousTypes();
                        break;
                    case "4":
                        TestCat(inputHandler);
                        break;
                    case "5":
                        TestFraction(inputHandler);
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

        /// <summary>
        /// Тестирует создание анонимных типов из объекта и массива анонимных типов.
        /// </summary>
        private static void TestAnonymousTypes()
        {
            Book book = null;
            var anonymousBook = null;
            Random randomGenerator = null;
            var coordinatesArray = null;
            int index = 0;
            int randomX = 0;
            int randomY = 0;

            book = new Book("Война и мир", "Лев Толстой", 1869);
            Console.WriteLine($"\nИсходная книга: {book}");

            anonymousBook = new { book.Title, book.Author };
            Console.WriteLine($"\nАнонимный тип (только Title и Author):");
            Console.WriteLine($"Название: {anonymousBook.Title}");
            Console.WriteLine($"Автор: {anonymousBook.Author}");

            randomGenerator = new Random();
            coordinatesArray = new[]
            {
                new { X = randomGenerator.Next(1, 100), Y = randomGenerator.Next(1, 100) },
                new { X = randomGenerator.Next(1, 100), Y = randomGenerator.Next(1, 100) },
                new { X = randomGenerator.Next(1, 100), Y = randomGenerator.Next(1, 100) },
                new { X = randomGenerator.Next(1, 100), Y = randomGenerator.Next(1, 100) },
                new { X = randomGenerator.Next(1, 100), Y = randomGenerator.Next(1, 100) }
            };

            Console.WriteLine("\nМассив анонимных типов (координаты):");
            for (index = 0; index < coordinatesArray.Length; index++)
            {
                randomX = coordinatesArray[index].X;
                randomY = coordinatesArray[index].Y;
                Console.WriteLine($"Точка {index + 1}: X = {randomX}, Y = {randomY}");
            }
        }

        /// <summary>
        /// Тестирует класс Кот и интерфейс мяуканья.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestCat(Checked inputHandler)
        {
            Console.WriteLine("\nЗадание 4 (Кот) - в разработке");
        }

        /// <summary>
        /// Тестирует класс Дробь и операции с дробями.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestFraction(Checked inputHandler)
        {
            Console.WriteLine("\nЗадание 5 (Дроби) - в разработке");
        }
    }
}