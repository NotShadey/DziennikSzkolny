using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using DziennikSzkolny.ViewModels;
using System.Windows;

namespace DziennikSzkolny.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm;
        private readonly DatabaseService _db;

        public LoginWindow()
        {
            InitializeComponent();
            _db = new DatabaseService();
            _vm = new LoginViewModel(_db);
            DataContext = _vm;
            _vm.LoginSuccessful += OnLoginSuccessful;
        }

        private void OnLoginClick(object sender, RoutedEventArgs e)
        {
            _vm.ExecuteLoginWithPassword(PasswordBox.Password);
        }

        private void OnLoginSuccessful(User user)
        {
            Window nextWindow = user.Role switch
            {
                "Admin" => new AdminWindow(_db),
                "Teacher" => new TeacherWindow(_db, user),
                "Student" => new StudentWindow(_db, user),
                _ => throw new InvalidOperationException("Unknown role")
            };
            nextWindow.Show();
            Close();
        }
    }
}
