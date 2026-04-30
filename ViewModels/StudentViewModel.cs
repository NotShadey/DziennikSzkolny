using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using System.Collections.ObjectModel;

namespace DziennikSzkolny.ViewModels
{
    public class StudentViewModel : BaseViewModel
    {
        public Student Student { get; }
        public ObservableCollection<SubjectGrades> SubjectGrades { get; } = new();

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public StudentViewModel(DatabaseService db, Student student)
        {
            Student = student;
            var grades = db.GetGradesByStudent(student.Id);
            var grouped = grades.GroupBy(g => g.SubjectName)
                                .OrderBy(g => g.Key);
            foreach (var group in grouped)
            {
                var sg = new SubjectGrades
                {
                    SubjectName = group.Key,
                    Grades = group.OrderBy(g => g.Date).ToList()
                };
                SubjectGrades.Add(sg);
            }
            if (SubjectGrades.Count == 0)
                StatusMessage = "Brak ocen do wyświetlenia.";
        }
    }
}
