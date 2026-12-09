using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Класс, представляющий кота с именем и способностью мяукать.
    /// </summary>
    internal class Cat : IMeow
    {
        private string _name;

        /// <summary>
        /// Инициализирует новый экземпляр класса Cat с указанным именем.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым.");
            }
            _name = name;
        }

        /// <summary>
        /// Возвращает строковое представление кота.
        /// </summary>
        /// <returns>Строка вида "кот: Имя".</returns>
        public override string ToString()
        {
            return $"кот: {_name}";
        }

        /// <summary>
        /// Издает звук мяуканья один раз.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{_name}: мяу!");
        }

        /// <summary>
        /// Издает звук мяуканья указанное количество раз.
        /// </summary>
        /// <param name="count">Количество мяуканий.</param>
        public void Meow(int count)
        {
            string meowSound = "";
            int index = 0;

            for (index = 0; index < count; index++)
            {
                if (index > 0)
                {
                    meowSound += "-";
                }
                meowSound += "мяу";
            }

            Console.WriteLine($"{_name}: {meowSound}!");
        }
    }
}