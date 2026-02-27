using System.Collections.ObjectModel;
using System.Windows;
using LibraryManagement.Data.Entities;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Views
{
    public partial class BookEditWindow : Window
    {
        public Book Book { get; private set; }

        public BookEditWindow(ObservableCollection<Author> authors, ObservableCollection<Genre> genres, Book book = null)
        {
            InitializeComponent();

            if (book == null)
            {
                Book = new Book();
                DataContext = new BookEditViewModel(Book, authors, genres);
            }
            else
            {
                Book = book;
                DataContext = new BookEditViewModel(Book, authors, genres, true);
            }
        }
    }
}