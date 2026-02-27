using System;
using System.Windows;/*возможно придется убить*/
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagement.Data.MyDbContext;
using LibraryManagement.Data.Entities;

namespace LibraryManagement.ViewModels
{
    public class AuthorsViewModel : BaseViewModel
    {
        private LibraryContext _context;
        private ObservableCollection<Author> _authors;
        private Author _selectedAuthor;
        private string _firstName;
        private string _lastName;
        private DateTime? _birthDate;
        private string _country;
        private string _statusMessage;

        public AuthorsViewModel()
        {
            _context = new LibraryContext();
            LoadAuthors();

            AddCommand = new RelayCommand(Add);
            EditCommand = new RelayCommand(Edit, CanEditOrDelete);
            DeleteCommand = new RelayCommand(Delete, CanEditOrDelete);
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        public ObservableCollection<Author> Authors
        {
            get => _authors;
            set => SetProperty(ref _authors, value);
        }

        public Author SelectedAuthor
        {
            get => _selectedAuthor;
            set
            {
                SetProperty(ref _selectedAuthor, value);
                if (value != null)
                {
                    FirstName = value.FirstName;
                    LastName = value.LastName;
                    BirthDate = value.BirthDate;
                    Country = value.Country;
                }
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set => SetProperty(ref _firstName, value);
        }

        public string LastName
        {
            get => _lastName;
            set => SetProperty(ref _lastName, value);
        }

        public DateTime? BirthDate
        {
            get => _birthDate;
            set => SetProperty(ref _birthDate, value);
        }

        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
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

        private void LoadAuthors()
        {
            Authors = new ObservableCollection<Author>(_context.Authors.ToList());
            StatusMessage = $"Всего авторов: {Authors.Count}";
        }

        private void Add()
        {
            ClearForm();
            SelectedAuthor = null;
            StatusMessage = "Добавление нового автора";
        }

        private void Edit()
        {
            StatusMessage = "Редактирование автора";
        }

        private bool CanEditOrDelete()
        {
            return SelectedAuthor != null;
        }

        private void Delete()
        {
            if (SelectedAuthor == null) return;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить этого автора?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _context.Authors.Remove(SelectedAuthor);
                _context.SaveChanges();
                LoadAuthors();
                ClearForm();
                StatusMessage = "Автор удален";
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   BirthDate.HasValue;
        }

        private void Save()
        {
            if (SelectedAuthor == null)
            {
                // Добавление нового автора
                var author = new Author
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    BirthDate = BirthDate.Value,
                    Country = Country
                };
                _context.Authors.Add(author);
                StatusMessage = "Автор добавлен";
            }
            else
            {
                // Редактирование существующего автора
                SelectedAuthor.FirstName = FirstName;
                SelectedAuthor.LastName = LastName;
                SelectedAuthor.BirthDate = BirthDate.Value;
                SelectedAuthor.Country = Country;
                StatusMessage = "Автор обновлен";
            }

            _context.SaveChanges();
            LoadAuthors();
        }

        private void Cancel()
        {
            if (SelectedAuthor != null)
            {
                FirstName = SelectedAuthor.FirstName;
                LastName = SelectedAuthor.LastName;
                BirthDate = SelectedAuthor.BirthDate;
                Country = SelectedAuthor.Country;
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
            FirstName = string.Empty;
            LastName = string.Empty;
            BirthDate = null;
            Country = string.Empty;
        }
    }
}