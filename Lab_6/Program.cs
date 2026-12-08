using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Главный класс программы, содержащий точку входа и методы тестирования делегатов.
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
                Console.WriteLine("1 - Задание 1 (Базовый делегат)");
                Console.WriteLine("2 - Задание 2 (Делегат как параметр)");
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
                        TestDelegateAsParameter(inputHandler);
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
        /// Тестирует передачу делегата в качестве параметра метода Calculate.
        /// </summary>
        /// <param name="inputHandler">Экземпляр класса для безопасного ввода данных.</param>
        private static void TestDelegateAsParameter(Checked inputHandler)
        {
            int firstNumber = 0;
            int secondNumber = 0;
            int additionResult = 0;
            int subtractionResult = 0;
            int multiplicationResult = 0;

            firstNumber = inputHandler.ReadInt("Введите первое число: ");
            secondNumber = inputHandler.ReadInt("Введите второе число: ");

            additionResult = Calculator.Calculate(firstNumber, secondNumber, Calculator.Add);
            subtractionResult = Calculator.Calculate(firstNumber, secondNumber, Calculator.Subtract);
            multiplicationResult = Calculator.Calculate(firstNumber, secondNumber, Calculator.Multiply);

            Console.WriteLine($"\nЧерез Calculate:");
            Console.WriteLine($"Сложение: {firstNumber} + {secondNumber} = {additionResult}");
            Console.WriteLine($"Вычитание: {firstNumber} - {secondNumber} = {subtractionResult}");
            Console.WriteLine($"Умножение: {firstNumber} * {secondNumber} = {multiplicationResult}");
        }
    }
}