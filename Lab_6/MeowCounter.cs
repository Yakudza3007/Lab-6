namespace ConsoleApp1
{
    /// <summary>
    /// Декоратор, который оборачивает объект IMeow и подсчитывает количество мяуканий.
    /// Позволяет считать мяукания без изменения исходного класса Кот.
    /// </summary>
    internal class MeowCounter : IMeow
    {
        private IMeow _wrappedObject;
        private int _meowCount;

        /// <summary>
        /// Инициализирует новый экземпляр класса MeowCounter.
        /// </summary>
        /// <param name="wrappedObject">Оборачиваемый объект, реализующий IMeow.</param>
        public MeowCounter(IMeow wrappedObject)
        {
            _wrappedObject = wrappedObject;
            _meowCount = 0;
        }

        /// <summary>
        /// Возвращает количество мяуканий, зафиксированных данным счетчиком.
        /// </summary>
        /// <returns>Количество вызовов метода Meow.</returns>
        public int GetMeowCount()
        {
            return _meowCount;
        }

        /// <summary>
        /// Издает звук мяуканья и увеличивает счетчик.
        /// </summary>
        public void Meow()
        {
            _meowCount++;
            _wrappedObject.Meow();
        }
    }
}