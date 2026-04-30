using DziennikSzkolny.Commands;
using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using System.Windows.Input;

namespace DziennikSzkolny.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        private string _login = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public string Login
        {
            get => _login;
            set { SetProperty(ref _login, value); ClearError(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand LoginCommand { get; }

        public event Action<User>? LoginSuccessful;

        public LoginViewModel(DatabaseService db)
        {
            _db = db;
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        public void ExecuteLoginWithPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(Login))
            {
                ErrorMessage = "Login nie może być pusty.";
                return;
            }
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ErrorMessage = "Hasło musi mieć co najmniej 6 znaków.";
                return;
            }

            IsLoading = true;
            var user = _db.Authenticate(Login.Trim(), password);
            IsLoading = false;

            if (user == null)
                ErrorMessage = "Nieprawidłowy login lub hasło.";
            else
                LoginSuccessful?.Invoke(user);
        }

        private void ExecuteLogin(object? _) {  }
        private void ClearError() => ErrorMessage = string.Empty;
    }
}
