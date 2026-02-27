using LibraryManagement.Data.Entities;

namespace LibraryManagement.ViewModels
{
    public class BookViewModel : BaseViewModel
    {
        private Book _book;

        public BookViewModel(Book book)
        {
            _book = book;
        }

        public int Id => _book.Id;
        public string Title => _book.Title;
        public string AuthorName => _book.Author?.FirstName + " " + _book.Author?.LastName;
        public string GenreName => _book.Genre?.Name;
        public string ISBN => _book.ISBN;
        public int PublishYear => _book.PublishYear;
        public int QuantityInStock => _book.QuantityInStock;
    }
}