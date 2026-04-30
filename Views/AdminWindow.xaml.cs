using DziennikSzkolny.Services;
using DziennikSzkolny.ViewModels;
using System.Windows;

namespace DziennikSzkolny.Views
{
    public partial class AdminWindow : Window
    {
        private readonly AdminViewModel _vm;

        public AdminWindow(DatabaseService db)
        {
            InitializeComponent();
            _vm = new AdminViewModel(db);
            DataContext = _vm;
        }

        private void OnLogout(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void TeacherPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _vm.TeacherPassword = TeacherPasswordBox.Password;
        }

        private void StudentPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _vm.StudentPassword = StudentPasswordBox.Password;
        }
    }
}
