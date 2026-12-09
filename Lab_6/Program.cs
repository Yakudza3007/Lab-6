using System;
using System.Collections.Generic;
using System.IO;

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
                Console.WriteLine("1 - Калькулятор");
                Console.WriteLine("2 - Расширяющие методы");
                Console.WriteLine("3 - Анонимные типы");
                Console.WriteLine("4 - Кот");
                Console.WriteLine("5 - Дроби");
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
                        TestAnonymousTypes(inputHandler);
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
        /// Заполняет файл числами, введёнными пользователем.
        /// </summary>
        /// <param name="fileName">Путь к файлу для записи чисел.</param>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void FillEvenNumbersFile(string fileName, Checked inputHandler)
        {
            int count = 0;
            int index = 0;
            int currentNumber = 0;

            count = inputHandler.ReadIntInRange("Введите количество чисел: ", 1, 100);

            using (StreamWriter writer = new StreamWriter(fileName, false))
            {
                for (index = 0; index < count; index++)
                {
                    currentNumber = inputHandler.ReadInt($"Число {index + 1}: ");
                    writer.WriteLine(currentNumber);
                }
            }
        }

        /// <summary>
        /// Считывает целые числа из файла. Проверяет существование файла перед чтением.
        /// </summary>
        /// <param name="fileName">Путь к файлу с числами.</param>
        /// <returns>Список считанных целых чисел.</returns>
        private static List<int> ReadEvenNumbersFromFile(string fileName)
        {
            List<int> numbers = new List<int>();
            string line = "";
            int currentNumber = 0;

            if (!File.Exists(fileName))
            {
                Console.WriteLine($"Ошибка: файл \"{fileName}\" не найден.");
                return numbers;
            }

            using (StreamReader reader = new StreamReader(fileName))
            {
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line.Trim(), out currentNumber))
                    {
                        numbers.Add(currentNumber);
                    }
                }
            }

            return numbers;
        }

        /// <summary>
        /// Тестирует расширяющий метод IsPalindrome (с клавиатуры) и SumEven (из файла).
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestExtensionMethods(Checked inputHandler)
        {
            string text = "";
            string fileName = "even_numbers.txt";
            List<int> numbers = new List<int>();
            bool palindromeResult = false;
            int evenSum = 0;
            int index = 0;

            text = inputHandler.ReadString("Введите строку для проверки на палиндром: ");
            palindromeResult = text.IsPalindrome();

            if (palindromeResult)
            {
                Console.WriteLine($"\nСтрока \"{text}\" является палиндромом.");
            }
            else
            {
                Console.WriteLine($"\nСтрока \"{text}\" не является палиндромом.");
            }

            Console.WriteLine("\nВведите числа для записи в файл:");
            FillEvenNumbersFile(fileName, inputHandler);
            numbers = ReadEvenNumbersFromFile(fileName);

            if (numbers.Count > 0)
            {
                Console.WriteLine("\nЧисла из файла:");
                for (index = 0; index < numbers.Count; index++)
                {
                    Console.Write(numbers[index] + " ");
                }
                Console.WriteLine();

                evenSum = numbers.SumEven();
                Console.WriteLine($"Сумма чётных чисел: {evenSum}");
            }
        }

        /// <summary>
        /// Тестирует создание анонимных типов из объекта и массива анонимных типов.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestAnonymousTypes(Checked inputHandler)
        {
            string bookTitle = "";
            string bookAuthor = "";
            int bookYear = 0;
            Book book = null;
            int index = 0;
            int randomX = 0;
            int randomY = 0;

            Console.WriteLine("\nВведите данные книги:");
            bookTitle = inputHandler.ReadString("Введите название книги: ");
            bookAuthor = inputHandler.ReadString("Введите автора книги: ");
            bookYear = inputHandler.ReadIntInRange("Введите год издания (1000-2100): ", 1000, 2100);

            book = new Book(bookTitle, bookAuthor, bookYear);
            Console.WriteLine($"\nИсходная книга: {book}");

            var anonymousBook = new { book.Title, book.Author };
            Console.WriteLine($"\nАнонимный тип (только Title и Author):");
            Console.WriteLine($"Название: {anonymousBook.Title}");
            Console.WriteLine($"Автор: {anonymousBook.Author}");

            Random randomGenerator = new Random();
            var coordinatesArray = new[]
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
        /// Тестирует класс Кот, интерфейс мяуканья и подсчет мяуканий через декоратор.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestCat(Checked inputHandler)
        {
            string firstCatName = "";
            string secondCatName = "";
            string thirdCatName = "";
            string dogName = "";
            int meowCount = 0;
            Cat firstCat = null;
            Cat secondCat = null;
            Cat thirdCat = null;
            Dog dog = null;
            MeowCounter firstCatCounter = null;
            MeowCounter secondCatCounter = null;
            MeowCounter thirdCatCounter = null;
            MeowCounter dogCounter = null;
            IMeow[] meowingObjects = null;

            Console.WriteLine("\n=== Задание 4.1: Кот мяукает ===");
            firstCatName = inputHandler.ReadString("Введите имя первого кота: ");
            firstCat = new Cat(firstCatName);
            Console.WriteLine($"Создан: {firstCat}");

            Console.WriteLine("\nМяуканье один раз:");
            firstCat.Meow();

            meowCount = inputHandler.ReadIntInRange("Сколько раз мяукать? ", 1, 20);
            Console.WriteLine($"\nМяуканье {meowCount} раз:");
            firstCat.Meow(meowCount);

            Console.WriteLine("\n=== Задание 4.2: Интерфейс Мяуканье ===");
            secondCatName = inputHandler.ReadString("Введите имя второго кота: ");
            thirdCatName = inputHandler.ReadString("Введите имя третьего кота: ");
            dogName = inputHandler.ReadString("Введите имя собаки: ");

            secondCat = new Cat(secondCatName);
            thirdCat = new Cat(thirdCatName);
            dog = new Dog(dogName);

            firstCatCounter = new MeowCounter(firstCat);
            secondCatCounter = new MeowCounter(secondCat);
            thirdCatCounter = new MeowCounter(thirdCat);
            dogCounter = new MeowCounter(dog);

            meowingObjects = new IMeow[] { firstCatCounter, secondCatCounter, thirdCatCounter, dogCounter };

            Console.WriteLine("\nВызов мяуканья у всех объектов:");
            MakeAllMeow(meowingObjects);

            Console.WriteLine("\n=== Задание 4.3: Количество мяуканий ===");
            Console.WriteLine($"{firstCatName} мяукал: {firstCatCounter.GetMeowCount()} раз");
            Console.WriteLine($"{secondCatName} мяукал: {secondCatCounter.GetMeowCount()} раз");
            Console.WriteLine($"{thirdCatName} мяукал: {thirdCatCounter.GetMeowCount()} раз");
            Console.WriteLine($"{dogName} мяукал: {dogCounter.GetMeowCount()} раз");
        }

        /// <summary>
        /// Вызывает мяуканье у всех объектов, реализующих интерфейс IMeow.
        /// </summary>
        /// <param name="meowingObjects">Массив объектов, способных мяукать.</param>
        private static void MakeAllMeow(IMeow[] meowingObjects)
        {
            int index = 0;

            for (index = 0; index < meowingObjects.Length; index++)
            {
                meowingObjects[index].Meow();
            }
        }

        /// <summary>
        /// Считывает дробь с консоли с проверкой знаменателя на ноль.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        /// <param name="fractionName">Название дроби для подсказки пользователю.</param>
        /// <returns>Новый объект Fraction.</returns>
        private static Fraction ReadFraction(Checked inputHandler, string fractionName)
        {
            int numerator = 0;
            int denominator = 0;

            Console.WriteLine($"\nВвод дроби {fractionName}:");
            numerator = inputHandler.ReadInt($"Числитель: ");
            denominator = inputHandler.ReadInt("Знаменатель: ");

            while (denominator == 0)
            {
                Console.WriteLine("Ошибка: знаменатель не может быть равен нулю.");
                denominator = inputHandler.ReadInt("Введите знаменатель ещё раз: ");
            }

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Тестирует класс Дробь, операции, сравнение, клонирование и кэширование.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestFraction(Checked inputHandler)
        {
            Fraction firstFraction = null;
            Fraction secondFraction = null;
            Fraction thirdFraction = null;
            Fraction resultFraction = null;
            Fraction clonedFraction = null;
            Fraction equalFraction = null;
            CachedFraction cachedFraction = null;
            bool isEqual = false;
            bool isSameObject = false;

            Console.WriteLine("\n=== Задание 5.1: Арифметика дробей ===");
            firstFraction = ReadFraction(inputHandler, "1");
            secondFraction = ReadFraction(inputHandler, "2");
            thirdFraction = ReadFraction(inputHandler, "3");

            Console.WriteLine($"\nСозданы дроби: {firstFraction}, {secondFraction}, {thirdFraction}");

            resultFraction = firstFraction + secondFraction;
            Console.WriteLine($"{firstFraction} + {secondFraction} = {resultFraction}");

            resultFraction = firstFraction * secondFraction;
            Console.WriteLine($"{firstFraction} * {secondFraction} = {resultFraction}");

            resultFraction = (firstFraction + secondFraction) / thirdFraction - 5;
            Console.WriteLine($"({firstFraction} + {secondFraction}) / {thirdFraction} - 5 = {resultFraction}");

            Console.WriteLine("\n=== Задание 5.2: Сравнение дробей ===");
            Fraction compareFraction1 = ReadFraction(inputHandler, "1 для сравнения");
            Fraction compareFraction2 = ReadFraction(inputHandler, "2 для сравнения");
            isEqual = (compareFraction1 == compareFraction2);

            if (isEqual)
            {
                Console.WriteLine($"{compareFraction1} и {compareFraction2} — дроби равны.");
            }
            else
            {
                Console.WriteLine($"{compareFraction1} и {compareFraction2} — дроби не равны.");
            }

            Console.WriteLine("\n=== Задание 5.3: Клонирование ===");
            clonedFraction = (Fraction)firstFraction.Clone();
            Console.WriteLine($"Оригинал: {firstFraction}");
            Console.WriteLine($"Клон: {clonedFraction}");

            isSameObject = ReferenceEquals(firstFraction, clonedFraction);
            if (isSameObject)
            {
                Console.WriteLine("Это один и тот же объект в памяти.");
            }
            else
            {
                Console.WriteLine("Это разные объекты в памяти, но с одинаковыми значениями.");
            }

            Console.WriteLine("\n=== Задание 5.4: Кэширование ===");
            cachedFraction = new CachedFraction(1, 3);
            Console.WriteLine($"Вещественное значение (первый раз): {cachedFraction.GetRealValue():F2}");
            Console.WriteLine($"Вещественное значение (из кэша): {cachedFraction.GetRealValue():F2}");

            cachedFraction.SetNumerator(2);
            Console.WriteLine($"После изменения числителя: {cachedFraction.GetRealValue():F2}");
        }
    }
}