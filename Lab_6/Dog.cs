using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Произвольный класс собаки, реализующий интерфейс IMeow для тестирования.
    /// </summary>
    internal class Dog : IMeow
    {
        private string _name;

        /// <summary>
        /// Инициализирует новый экземпляр класса Dog с указанным именем.
        /// </summary>
        /// <param name="name">Имя собаки.</param>
        public Dog(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя собаки не может быть пустым.");
            }
            _name = name;
        }

        /// <summary>
        /// Издает звук мяуканья (для собаки - иронично).
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{_name}: мяу!");
        }
    }
}