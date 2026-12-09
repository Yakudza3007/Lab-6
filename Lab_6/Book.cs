using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Класс, представляющий книгу с названием, автором и годом издания.
    /// </summary>
    internal class Book
    {
        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Год издания книги.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса Book с проверкой входных данных.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Название книги не может быть пустым.");
            }
            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Автор книги не может быть пустым.");
            }
            if (year < 1000 || year > 2100)
            {
                throw new ArgumentException("Год издания должен быть от 1000 до 2100.");
            }

            Title = title;
            Author = author;
            Year = year;
        }

        /// <summary>
        /// Возвращает строковое представление книги.
        /// </summary>
        /// <returns>Строка вида "Title, Author, Year".</returns>
        public override string ToString()
        {
            return $"{Title}, {Author}, {Year}";
        }
    }
}