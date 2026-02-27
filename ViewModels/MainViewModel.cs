using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Data.Entity;
using LibraryManagement.Data.MyDbContext;
using LibraryManagement.Data.Entities;
using LibraryManagement.Views;

namespace LibraryManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private LibraryContext _context;
        private ObservableCollection<BookViewModel> _books;
        private ObservableCollection<Author> _authors;
        private ObservableCollection<Genre> _genres;
        private Author _selectedAuthorFilter;
        private Genre _selectedGenreFilter;
        private string _searchText;
        private BookViewModel _selectedBook;

        public MainViewModel()
        {
            _context = new LibraryContext();
            _context.Database.CreateIfNotExists();

            LoadData();

            AddBookCommand = new RelayCommand(AddBook);
            EditBookCommand = new RelayCommand(EditBook, CanEditOrDeleteBook);
            DeleteBookCommand = new RelayCommand(DeleteBook, CanEditOrDeleteBook);
            ManageAuthorsCommand = new RelayCommand(ManageAuthors);
            ManageGenresCommand = new RelayCommand(ManageGenres);
        }

        public ObservableCollection<BookViewModel> Books
        {
            get => _books;
            set => SetProperty(ref _books, value);
        }

        public ObservableCollection<Author> Authors
        {
            get => _authors;
            set => SetProperty(ref _authors, value);
        }

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set => SetProperty(ref _genres, value);
        }

        public Author SelectedAuthorFilter
        {
            get => _selectedAuthorFilter;
            set
            {
                SetProperty(ref _selectedAuthorFilter, value);
                FilterBooks();
            }
        }

        public Genre SelectedGenreFilter
        {
            get => _selectedGenreFilter;
            set
            {
                SetProperty(ref _selectedGenreFilter, value);
                FilterBooks();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterBooks();
            }
        }

        public BookViewModel SelectedBook
        {
            get => _selectedBook;
            set
            {
                SetProperty(ref _selectedBook, value);
                CommandManager.InvalidateRequerySuggested();
            }
        }


        public int TotalBooksInStock => Books?.Sum(b => b.QuantityInStock) ?? 0;

        public ICommand AddBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand ManageAuthorsCommand { get; }
        public ICommand ManageGenresCommand { get; }

        private void LoadData()
        {
            _authors = new ObservableCollection<Author>(_context.Authors.ToList());
            _genres = new ObservableCollection<Genre>(_context.Genres.ToList());

            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .ToList();

            Books = new ObservableCollection<BookViewModel>(
                books.Select(b => new BookViewModel(b))
            );

            OnPropertyChanged(nameof(TotalBooksInStock));
        }

        private void FilterBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(b => b.Title.Contains(SearchText));
            }

            if (SelectedAuthorFilter != null)
            {
                query = query.Where(b => b.AuthorId == SelectedAuthorFilter.Id);
            }

            if (SelectedGenreFilter != null)
            {
                query = query.Where(b => b.GenreId == SelectedGenreFilter.Id);
            }

            var filteredBooks = query.ToList();
            Books = new ObservableCollection<BookViewModel>(
                filteredBooks.Select(b => new BookViewModel(b))
            );

            OnPropertyChanged(nameof(TotalBooksInStock));
        }

        private void AddBook()
        {
            var window = new BookEditWindow(_authors, _genres);
            if (window.ShowDialog() == true)
            {
                _context.Books.Add(window.Book);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void EditBook()
        {
            if (SelectedBook == null) return;

            var book = _context.Books.Find(SelectedBook.Id);
            if (book != null)
            {
                var window = new BookEditWindow(_authors, _genres, book);
                if (window.ShowDialog() == true)
                {
                    _context.Entry(book).State = EntityState.Modified;
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private bool CanEditOrDeleteBook()
        {
            return SelectedBook != null;
        }

        private void DeleteBook()
        {
            if (SelectedBook == null) return;

            var result = System.Windows.MessageBox.Show(
                "Вы уверены, что хотите удалить эту книгу?",
                "Подтверждение удаления",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                var book = _context.Books.Find(SelectedBook.Id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }
        private void RefreshFilters()
        {
            // Сохраняем выбранные фильтры
            var selectedAuthorId = SelectedAuthorFilter?.Id;
            var selectedGenreId = SelectedGenreFilter?.Id;

            // Перезагружаем авторов и жанры
            Authors = new ObservableCollection<Author>(_context.Authors.ToList());
            Genres = new ObservableCollection<Genre>(_context.Genres.ToList());

            SelectedAuthorFilter = Authors.FirstOrDefault(a => a.Id == selectedAuthorId);
            SelectedGenreFilter = Genres.FirstOrDefault(g => g.Id == selectedGenreId);

            OnPropertyChanged(nameof(Authors));
            OnPropertyChanged(nameof(Genres));
        }
        private void ManageAuthors()
        {
            var window = new AuthorsWindow();
            window.ShowDialog();
            RefreshFilters();
            LoadData();
        }

        private void ManageGenres()
        {
            var window = new GenresWindow();
            window.ShowDialog();
            RefreshFilters();
            LoadData();
        }

    }
}