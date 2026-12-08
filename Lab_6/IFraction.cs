namespace ConsoleApp1
{
    /// <summary>
    /// Интерфейс для работы с дробями: получение вещественного значения и изменение полей.
    /// </summary>
    internal interface IFraction
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        double GetRealValue();

        /// <summary>
        /// Устанавливает новое значение числителя.
        /// </summary>
        /// <param name="value">Новый числитель.</param>
        void SetNumerator(int value);

        /// <summary>
        /// Устанавливает новое значение знаменателя.
        /// </summary>
        /// <param name="value">Новый знаменатель.</param>
        void SetDenominator(int value);
    }
}