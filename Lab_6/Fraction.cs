using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Класс, представляющий математическую дробь с поддержкой арифметических операций.
    /// </summary>
    internal class Fraction : ICloneable, IEquatable<Fraction>, IFraction
    {
        private int _numerator;
        private int _denominator;

        /// <summary>
        /// Инициализирует новый экземпляр дроби и сокращает её.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int greatestCommonDivisor = GetGreatestCommonDivisor(Math.Abs(numerator), denominator);
            _numerator = numerator / greatestCommonDivisor;
            _denominator = denominator / greatestCommonDivisor;
        }

        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Numerator
        {
            get { return _numerator; }
        }

        /// <summary>
        /// Знаменатель дроби.
        /// </summary>
        public int Denominator
        {
            get { return _denominator; }
        }

        /// <summary>
        /// Вычисляет наибольший общий делитель двух чисел.
        /// </summary>
        /// <param name="firstNumber">Первое число.</param>
        /// <param name="secondNumber">Второе число.</param>
        /// <returns>Наибольший общий делитель.</returns>
        private static int GetGreatestCommonDivisor(int firstNumber, int secondNumber)
        {
            while (secondNumber != 0)
            {
                int temp = secondNumber;
                secondNumber = firstNumber % secondNumber;
                firstNumber = temp;
            }
            return firstNumber;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида "числитель/знаменатель".</returns>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }

        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        public virtual double GetRealValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>
        /// Устанавливает новое значение числителя.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        public virtual void SetNumerator(int value)
        {
            int greatestCommonDivisor = GetGreatestCommonDivisor(Math.Abs(value), _denominator);
            _numerator = value / greatestCommonDivisor;
            _denominator = _denominator / greatestCommonDivisor;
        }

        /// <summary>
        /// Устанавливает новое значение знаменателя.
        /// </summary>
        /// <param name="value">Новый знаменатель.</param>
        public virtual void SetDenominator(int value)
        {
            if (value == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            }

            if (value < 0)
            {
                _numerator = -_numerator;
                value = -value;
            }

            int greatestCommonDivisor = GetGreatestCommonDivisor(Math.Abs(_numerator), value);
            _numerator = _numerator / greatestCommonDivisor;
            _denominator = value / greatestCommonDivisor;
        }

        /// <summary>
        /// Создает копию текущей дроби.
        /// </summary>
        /// <returns>Новый объект Fraction с теми же значениями.</returns>
        public object Clone()
        {
            return new Fraction(_numerator, _denominator);
        }

        /// <summary>
        /// Сравнивает текущую дробь с другой по значению.
        /// </summary>
        /// <param name="other">Другая дробь.</param>
        /// <returns>True, если дроби равны.</returns>
        public bool Equals(Fraction other)
        {
            if (other == null)
            {
                return false;
            }
            return _numerator == other._numerator && _denominator == other._denominator;
        }

        /// <summary>
        /// Переопределение метода Equals для object.
        /// </summary>
        public override bool Equals(object obj)
        {
            return Equals(obj as Fraction);
        }

        /// <summary>
        /// Возвращает хеш-код дроби.
        /// </summary>
        public override int GetHashCode()
        {
            return _numerator.GetHashCode() ^ _denominator.GetHashCode();
        }

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Fraction first, Fraction second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }
            if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
            {
                return false;
            }
            return first.Equals(second);
        }

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Fraction first, Fraction second)
        {
            return !(first == second);
        }

        /// <summary>
        /// Сложение двух дробей.
        /// </summary>
        public static Fraction operator +(Fraction first, Fraction second)
        {
            int newNumerator = first._numerator * second._denominator + second._numerator * first._denominator;
            int newDenominator = first._denominator * second._denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Сложение дроби и целого числа.
        /// </summary>
        public static Fraction operator +(Fraction fraction, int number)
        {
            return fraction + new Fraction(number, 1);
        }

        /// <summary>
        /// Сложение целого числа и дроби.
        /// </summary>
        public static Fraction operator +(int number, Fraction fraction)
        {
            return fraction + number;
        }

        /// <summary>
        /// Вычитание двух дробей.
        /// </summary>
        public static Fraction operator -(Fraction first, Fraction second)
        {
            int newNumerator = first._numerator * second._denominator - second._numerator * first._denominator;
            int newDenominator = first._denominator * second._denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Вычитание целого числа из дроби.
        /// </summary>
        public static Fraction operator -(Fraction fraction, int number)
        {
            return fraction - new Fraction(number, 1);
        }

        /// <summary>
        /// Вычитание дроби из целого числа.
        /// </summary>
        public static Fraction operator -(int number, Fraction fraction)
        {
            return new Fraction(number, 1) - fraction;
        }

        /// <summary>
        /// Умножение двух дробей.
        /// </summary>
        public static Fraction operator *(Fraction first, Fraction second)
        {
            return new Fraction(first._numerator * second._numerator, first._denominator * second._denominator);
        }

        /// <summary>
        /// Умножение дроби на целое число.
        /// </summary>
        public static Fraction operator *(Fraction fraction, int number)
        {
            return fraction * new Fraction(number, 1);
        }

        /// <summary>
        /// Умножение целого числа на дробь.
        /// </summary>
        public static Fraction operator *(int number, Fraction fraction)
        {
            return fraction * number;
        }

        /// <summary>
        /// Деление двух дробей.
        /// </summary>
        public static Fraction operator /(Fraction first, Fraction second)
        {
            if (second._numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль.");
            }
            return new Fraction(first._numerator * second._denominator, first._denominator * second._numerator);
        }

        /// <summary>
        /// Деление дроби на целое число.
        /// </summary>
        public static Fraction operator /(Fraction fraction, int number)
        {
            return fraction / new Fraction(number, 1);
        }

        /// <summary>
        /// Деление целого числа на дробь.
        /// </summary>
        public static Fraction operator /(int number, Fraction fraction)
        {
            return new Fraction(number, 1) / fraction;
        }
    }
}