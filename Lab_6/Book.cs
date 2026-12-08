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
        /// Инициализирует новый экземпляр класса Book.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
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