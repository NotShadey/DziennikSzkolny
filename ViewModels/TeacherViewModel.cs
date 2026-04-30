using DziennikSzkolny.Commands;
using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DziennikSzkolny.ViewModels
{
    public class TeacherViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public Teacher Teacher { get; }

        public ObservableCollection<Class> Classes { get; } = new();
        private Class? _selectedClass;
        public Class? SelectedClass
        {
            get => _selectedClass;
            set { SetProperty(ref _selectedClass, value); LoadGrades(); }
        }


        public ObservableCollection<Subject> Subjects { get; } = new();
        private Subject? _filterSubject;
        public Subject? FilterSubject
        {
            get => _filterSubject;
            set { SetProperty(ref _filterSubject, value); LoadGrades(); }
        }


        public ObservableCollection<Grade> Grades { get; } = new();
        private Grade? _selectedGrade;
        public Grade? SelectedGrade
        {
            get => _selectedGrade;
            set
            {
                if (SetProperty(ref _selectedGrade, value))
                {
                }
            }
        }


        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); FilterGrades(); }
        }

        private List<Grade> _allGrades = new();

        public ObservableCollection<Student> Students { get; } = new();
        private Student? _gradeStudent;
        public Student? GradeStudent { get => _gradeStudent; set { SetProperty(ref _gradeStudent, value); GradeStudentError = string.Empty; } }
        private Subject? _gradeSubject;
        public Subject? GradeSubject { get => _gradeSubject; set { SetProperty(ref _gradeSubject, value); GradeSubjectError = string.Empty; } }
        private string _gradeValue = string.Empty;
        public string GradeValue { get => _gradeValue; set { SetProperty(ref _gradeValue, value); GradeValueError = string.Empty; } }
        private DateTime _gradeDate = DateTime.Today;
        public DateTime GradeDate { get => _gradeDate; set { SetProperty(ref _gradeDate, value); GradeDateError = string.Empty; } }
        private bool _isEditingGrade;
        public bool IsEditingGrade { get => _isEditingGrade; set => SetProperty(ref _isEditingGrade, value); }
        public string GradeStudentError { get => _gradeStudentError; set => SetProperty(ref _gradeStudentError, value); }
        private string _gradeStudentError = string.Empty;
        public string GradeSubjectError { get => _gradeSubjectError; set => SetProperty(ref _gradeSubjectError, value); }
        private string _gradeSubjectError = string.Empty;
        public string GradeValueError { get => _gradeValueError; set => SetProperty(ref _gradeValueError, value); }
        private string _gradeValueError = string.Empty;
        public string GradeDateError { get => _gradeDateError; set => SetProperty(ref _gradeDateError, value); }
        private string _gradeDateError = string.Empty;

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        private bool _isError;
        public bool IsError { get => _isError; set => SetProperty(ref _isError, value); }

        public ICommand AddGradeFormCommand { get; }
        public ICommand SaveGradeCommand { get; }
        public ICommand EditGradeCommand { get; }
        public ICommand DeleteGradeCommand { get; }
        public ICommand CancelGradeCommand { get; }
        public ICommand ClearFilterCommand { get; }

        public TeacherViewModel(DatabaseService db, Teacher teacher)
        {
            _db = db;
            Teacher = teacher;

            AddGradeFormCommand = new RelayCommand(_ => StartAddGrade());
            SaveGradeCommand = new RelayCommand(_ => ExecuteSaveGrade());
            EditGradeCommand = new RelayCommand(p => { if (p is Grade g) StartEditGrade(g); });
            DeleteGradeCommand = new RelayCommand(p => { if (p is Grade g) ExecuteDeleteGrade(g); });
            CancelGradeCommand = new RelayCommand(_ => { IsEditingGrade = false; SelectedGrade = null; ClearGradeForm(); });
            ClearFilterCommand = new RelayCommand(_ => { FilterSubject = null; SearchText = string.Empty; });

            LoadData();
        }

        private void LoadData()
        {
            Classes.Clear();
            foreach (var c in _db.GetTeacherClasses(Teacher.Id)) Classes.Add(c);

            Subjects.Clear();
            foreach (var s in _db.GetTeacherSubjects(Teacher.Id)) Subjects.Add(s);

            SelectedClass = Classes.FirstOrDefault();
        }

        private void LoadGrades()
        {
            if (SelectedClass == null) { Grades.Clear(); return; }

            Students.Clear();
            foreach (var s in _db.GetStudentsByClass(SelectedClass.Id)) Students.Add(s);

            _allGrades = _db.GetGradesByStudentAndClass(SelectedClass.Id,
                FilterSubject?.Id);

            FilterGrades();
        }

        private void FilterGrades()
        {
            Grades.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _allGrades
                : _allGrades.Where(g => g.StudentName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            foreach (var g in filtered) Grades.Add(g);
        }

        private void StartAddGrade()
        {
            SelectedGrade = null;
            ClearGradeForm();
            IsEditingGrade = true;
        }

        private void StartEditGrade(Grade grade)
        {
            GradeStudent = Students.FirstOrDefault(s => s.Id == grade.StudentId);
            GradeSubject = Subjects.FirstOrDefault(s => s.Id == grade.SubjectId);
            GradeValue = grade.Value.ToString();
            GradeDate = grade.Date;
            IsEditingGrade = true;
        }

        private void PopulateEditForm()
        {
            if (SelectedGrade == null) return;

            GradeStudent = Students.FirstOrDefault(s => s.Id == SelectedGrade.StudentId);
            GradeSubject = Subjects.FirstOrDefault(s => s.Id == SelectedGrade.SubjectId);
            GradeValue = SelectedGrade.Value.ToString();
            GradeDate = SelectedGrade.Date;
            IsEditingGrade = true;
        }

        private void ExecuteSaveGrade()
        {
            bool valid = true;
            GradeStudentError = string.Empty; GradeSubjectError = string.Empty;
            GradeValueError = string.Empty; GradeDateError = string.Empty;

            if (GradeStudent == null) { GradeStudentError = "Wybierz ucznia."; valid = false; }
            if (GradeSubject == null) { GradeSubjectError = "Wybierz przedmiot."; valid = false; }

            if (!int.TryParse(GradeValue, out int gradeInt) || gradeInt < 1 || gradeInt > 6)
            { GradeValueError = "Ocena musi być liczbą od 1 do 6."; valid = false; }

            if (GradeDate > DateTime.Today.AddDays(1))
            { GradeDateError = "Data nie może być w przyszłości."; valid = false; }

            if (!valid) return;

            try
            {
                if (SelectedGrade == null)
                {
                    _db.AddGrade(GradeStudent!.Id, GradeSubject!.Id, Teacher.Id, gradeInt, GradeDate);
                    ShowStatus("Ocena dodana.");
                }
                else
                {
                    _db.UpdateGrade(SelectedGrade.Id, gradeInt, GradeDate);
                    ShowStatus("Ocena zaktualizowana.");
                }
                IsEditingGrade = false;
                SelectedGrade = null;
                ClearGradeForm();
                LoadGrades();
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteDeleteGrade(Grade grade)
        {
            try
            {
                _db.DeleteGrade(grade.Id);
                LoadGrades();
                ShowStatus("Ocena usunięta.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ClearGradeForm()
        {
            GradeStudent = null; GradeSubject = null;
            GradeValue = string.Empty; GradeDate = DateTime.Today;
            GradeStudentError = string.Empty; GradeSubjectError = string.Empty;
            GradeValueError = string.Empty; GradeDateError = string.Empty;
        }

        private void ShowStatus(string msg, bool isError = false)
        {
            StatusMessage = msg;
            IsError = isError;
        }
    }
}
