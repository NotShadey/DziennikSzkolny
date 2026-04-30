using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using DziennikSzkolny.ViewModels;
using System.Windows;

namespace DziennikSzkolny.Views
{
    public partial class TeacherWindow : Window
    {
        private readonly TeacherViewModel _vm;

        public TeacherWindow(DatabaseService db, User user)
        {
            InitializeComponent();
            var teacher = db.GetTeacherByUserId(user.Id);
            if (teacher == null)
            {
                MessageBox.Show("Nie znaleziono danych nauczyciela.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            _vm = new TeacherViewModel(db, teacher);
            DataContext = _vm;
        }

        private void OnLogout(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
