using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using DziennikSzkolny.ViewModels;
using System.Windows;

namespace DziennikSzkolny.Views
{
    public partial class StudentWindow : Window
    {
        public StudentWindow(DatabaseService db, User user)
        {
            InitializeComponent();
            var student = db.GetStudentByUserId(user.Id);
            if (student == null)
            {
                MessageBox.Show("Nie znaleziono danych ucznia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            DataContext = new StudentViewModel(db, student);
        }

        private void OnLogout(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
