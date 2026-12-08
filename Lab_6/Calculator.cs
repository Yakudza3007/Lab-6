using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Класс, содержащий базовые математические операции и объявление делегата.
    /// </summary>
    internal class Calculator
    {
        /// <summary>
        /// Делегат для математической операции, принимающей два целых числа и возвращающей целое число.
        /// </summary>
        /// <param name="firstNumber">Первое число.</param>
        /// <param name="secondNumber">Второе число.</param>
        /// <returns>Результат математической операции.</returns>
        public delegate int MathOperation(int firstNumber, int secondNumber);

        /// <summary>
        /// Выполняет сложение двух чисел.
        /// </summary>
        /// <param name="firstNumber">Первое слагаемое.</param>
        /// <param name="secondNumber">Второе слагаемое.</param>
        /// <returns>Сумма двух чисел.</returns>
        public static int Add(int firstNumber, int secondNumber)
        {
            return firstNumber + secondNumber;
        }

        /// <summary>
        /// Выполняет вычитание второго числа из первого.
        /// </summary>
        /// <param name="firstNumber">Уменьшаемое.</param>
        /// <param name="secondNumber">Вычитаемое.</param>
        /// <returns>Разность двух чисел.</returns>
        public static int Subtract(int firstNumber, int secondNumber)
        {
            return firstNumber - secondNumber;
        }

        /// <summary>
        /// Выполняет умножение двух чисел.
        /// </summary>
        /// <param name="firstNumber">Первый множитель.</param>
        /// <param name="secondNumber">Второй множитель.</param>
        /// <returns>Произведение двух чисел.</returns>
        public static int Multiply(int firstNumber, int secondNumber)
        {
            return firstNumber * secondNumber;
        }

        /// <summary>
        /// Выполняет математическую операцию, переданную через делегат.
        /// </summary>
        /// <param name="firstNumber">Первое число.</param>
        /// <param name="secondNumber">Второе число.</param>
        /// <param name="operation">Делегат, указывающий на выполняемую операцию.</param>
        /// <returns>Результат выполнения переданной операции.</returns>
        public static int Calculate(int firstNumber, int secondNumber, MathOperation operation)
        {
            return operation(firstNumber, secondNumber);
        }
    }
}