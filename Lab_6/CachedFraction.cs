namespace ConsoleApp1
{
    /// <summary>
    /// Версия дроби, которая кэширует вычисление вещественного значения.
    /// </summary>
    internal class CachedFraction : Fraction
    {
        private double? _cachedRealValue;

        /// <summary>
        /// Инициализирует новый экземпляр кэшируемой дроби.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        public CachedFraction(int numerator, int denominator) : base(numerator, denominator)
        {
            _cachedRealValue = null;
        }

        /// <summary>
        /// Возвращает вещественное значение, используя кэш.
        /// </summary>
        /// <returns>Кэшированное или вычисленное вещественное значение.</returns>
        public override double GetRealValue()
        {
            if (!_cachedRealValue.HasValue)
            {
                _cachedRealValue = (double)Numerator / Denominator;
            }
            return _cachedRealValue.Value;
        }

        /// <summary>
        /// Устанавливает числитель и сбрасывает кэш.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        public override void SetNumerator(int value)
        {
            base.SetNumerator(value);
            _cachedRealValue = null;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэш.
        /// </summary>
        /// <param name="value">Новый знаменатель.</param>
        public override void SetDenominator(int value)
        {
            base.SetDenominator(value);
            _cachedRealValue = null;
        }
    }
}