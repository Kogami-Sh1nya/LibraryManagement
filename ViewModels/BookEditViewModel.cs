using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagement.Data.Entities;

namespace LibraryManagement.ViewModels
{
    public class BookEditViewModel : BaseViewModel
    {
        private Book _book;
        private ObservableCollection<Author> _authors;
        private ObservableCollection<Genre> _genres;
        private Author _selectedAuthor;
        private Genre _selectedGenre;
        private bool _isEditMode;
        private string _statusMessage;

        public BookEditViewModel(Book book, ObservableCollection<Author> authors,
                                 ObservableCollection<Genre> genres, bool isEditMode = false)
        {
            _book = book;
            _authors = authors;
            _genres = genres;
            _isEditMode = isEditMode;

            // Добавляем вычисляемое свойство FullName для отображения в ComboBox 
            /*
            foreach (var author in _authors)
            {
                author.FullName = $"{author.FirstName} {author.LastName}";
            }
            */
            if (isEditMode)
            {
                SelectedAuthor = authors.FirstOrDefault(a => a.Id == book.AuthorId);
                SelectedGenre = genres.FirstOrDefault(g => g.Id == book.GenreId);
                StatusMessage = "Редактирование книги";
            }
            else
            {
                StatusMessage = "Добавление новой книги";
            }

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        public string Title
        {
            get => _book.Title;
            set
            {
                _book.Title = value;
                OnPropertyChanged();
            }
        }

        public string ISBN
        {
            get => _book.ISBN;
            set
            {
                _book.ISBN = value;
                OnPropertyChanged();
            }
        }

        public int PublishYear
        {
            get => _book.PublishYear;
            set
            {
                _book.PublishYear = value;
                OnPropertyChanged();
            }
        }

        public int QuantityInStock
        {
            get => _book.QuantityInStock;
            set
            {
                _book.QuantityInStock = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Author> Authors => _authors;
        public ObservableCollection<Genre> Genres => _genres;

        public Author SelectedAuthor
        {
            get => _selectedAuthor;
            set
            {
                SetProperty(ref _selectedAuthor, value);
                if (value != null)
                {
                    _book.AuthorId = value.Id;
                    _book.Author = value;
                }
            }
        }

        public Genre SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                SetProperty(ref _selectedGenre, value);
                if (value != null)
                {
                    _book.GenreId = value.Id;
                    _book.Genre = value;
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string WindowTitle => _isEditMode ? "Редактирование книги" : "Добавление книги";

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Title) &&
                   !string.IsNullOrWhiteSpace(ISBN) &&
                   SelectedAuthor != null &&
                   SelectedGenre != null &&
                   PublishYear > 0 &&
                   PublishYear <= System.DateTime.Now.Year &&
                   QuantityInStock >= 0;
        }

        private void Save()
        {
            StatusMessage = "Сохранение...";
            System.Windows.Application.Current.Windows
                .OfType<System.Windows.Window>()
                .SingleOrDefault(w => w.DataContext == this)
                .DialogResult = true;/*deathnote*/
        }

        private void Cancel()
        {
            System.Windows.Application.Current.Windows
                .OfType<System.Windows.Window>()
                .SingleOrDefault(w => w.DataContext == this)
                .DialogResult = false;/*deathnote*/
        }
    }
}