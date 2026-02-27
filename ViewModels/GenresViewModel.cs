using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagement.Data.MyDbContext;
using LibraryManagement.Data.Entities;

namespace LibraryManagement.ViewModels
{
    public class GenresViewModel : BaseViewModel
    {
        private LibraryContext _context;
        private ObservableCollection<Genre> _genres;
        private Genre _selectedGenre;
        private string _name;
        private string _description;
        private string _statusMessage;

        public GenresViewModel()
        {
            _context = new LibraryContext();
            LoadGenres();

            AddCommand = new RelayCommand(Add);
            EditCommand = new RelayCommand(Edit, CanEditOrDelete);
            DeleteCommand = new RelayCommand(Delete, CanEditOrDelete);
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set => SetProperty(ref _genres, value);
        }

        public Genre SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                SetProperty(ref _selectedGenre, value);
                if (value != null)
                {
                    Name = value.Name;
                    Description = value.Description;
                }
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadGenres()
        {
            Genres = new ObservableCollection<Genre>(_context.Genres.ToList());
            StatusMessage = $"Всего жанров: {Genres.Count}";
        }

        private void Add()
        {
            ClearForm();
            SelectedGenre = null;
            StatusMessage = "Добавление нового жанра";
        }

        private void Edit()
        {
            StatusMessage = "Редактирование жанра";
        }

        private bool CanEditOrDelete()
        {
            return SelectedGenre != null;
        }

        private void Delete()
        {
            if (SelectedGenre == null) return;

            var result = System.Windows.MessageBox.Show(
                "Вы уверены, что хотите удалить этот жанр?",
                "Подтверждение удаления",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                _context.Genres.Remove(SelectedGenre);
                _context.SaveChanges();
                LoadGenres();
                ClearForm();
                StatusMessage = "Жанр удален";
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }

        private void Save()
        {
            if (SelectedGenre == null)
            {
                var genre = new Genre
                {
                    Name = Name,
                    Description = Description
                };
                _context.Genres.Add(genre);
                StatusMessage = "Жанр добавлен";
            }
            else
            {
                SelectedGenre.Name = Name;
                SelectedGenre.Description = Description;
                StatusMessage = "Жанр обновлен";
            }

            _context.SaveChanges();
            LoadGenres();
        }

        private void Cancel()
        {
            if (SelectedGenre != null)
            {
                Name = SelectedGenre.Name;
                Description = SelectedGenre.Description;
                StatusMessage = "Редактирование отменено";
            }
            else
            {
                ClearForm();
                StatusMessage = "";
            }
        }

        private void ClearForm()
        {
            Name = string.Empty;
            Description = string.Empty;
        }
    }
}