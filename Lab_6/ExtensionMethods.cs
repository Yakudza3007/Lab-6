using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    /// <summary>
    /// Статический класс, содержащий расширяющие методы для string и List&lt;int&gt;.
    /// </summary>
    internal static class ExtensionMethods
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом, сравнивая символы
        /// с двух концов без использования встроенных методов.
        /// </summary>
        /// <param name="text">Проверяемая строка.</param>
        /// <returns>True, если строка читается одинаково слева направо
        /// и справа налево, иначе false.</returns>
        public static bool IsPalindrome(this string text)
        {
            bool isPalindrome = true;
            int leftIndex = 0;
            int rightIndex = 0;

            if (text == null)
            {
                return false;
            }

            rightIndex = text.Length - 1;

            while (leftIndex < rightIndex)
            {
                if (text[leftIndex] != text[rightIndex])
                {
                    isPalindrome = false;
                    break;
                }
                leftIndex++;
                rightIndex--;
            }

            return isPalindrome;
        }

        /// <summary>
        /// Возвращает сумму только чётных элементов списка целых чисел.
        /// </summary>
        /// <param name="numbers">Список целых чисел.</param>
        /// <returns>Сумма чётных элементов списка.</returns>
        public static int SumEven(this List<int> numbers)
        {
            int sum = 0;
            int currentNumber = 0;
            int index = 0;

            if (numbers == null)
            {
                return 0;
            }

            for (index = 0; index < numbers.Count; index++)
            {
                currentNumber = numbers[index];
                if (currentNumber % 2 == 0)
                {
                    sum += currentNumber;
                }
            }

            return sum;
        }
    }
}