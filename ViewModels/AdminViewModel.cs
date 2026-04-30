using DziennikSzkolny.Commands;
using DziennikSzkolny.Models;
using DziennikSzkolny.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DziennikSzkolny.ViewModels
{
    public class SelectableItem<T> : BaseViewModel
    {
        private bool _isSelected;
        public T Item { get; set; }
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
        public SelectableItem(T item) { Item = item; }
    }

    public class AdminViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private string _currentView = "Classes";
        public string CurrentView { get => _currentView; set => SetProperty(ref _currentView, value); }


        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        private bool _isError;
        public bool IsError { get => _isError; set => SetProperty(ref _isError, value); }


        public ObservableCollection<Class> Classes { get; } = new();
        private Class? _selectedClass;
        public Class? SelectedClass { get => _selectedClass; set => SetProperty(ref _selectedClass, value); }
        private string _className = string.Empty;
        public string ClassName { get => _className; set { SetProperty(ref _className, value); ClassNameError = string.Empty; } }
        private string _classNameError = string.Empty;
        public string ClassNameError { get => _classNameError; set => SetProperty(ref _classNameError, value); }

        public ICommand AddClassCommand { get; }
        public ICommand EditClassCommand { get; }
        public ICommand DeleteClassCommand { get; }
        public ICommand SelectClassForEditCommand { get; }


        public ObservableCollection<Subject> Subjects { get; } = new();
        private Subject? _selectedSubject;
        public Subject? SelectedSubject { get => _selectedSubject; set => SetProperty(ref _selectedSubject, value); }
        private string _subjectName = string.Empty;
        public string SubjectName { get => _subjectName; set { SetProperty(ref _subjectName, value); SubjectNameError = string.Empty; } }
        private string _subjectNameError = string.Empty;
        public string SubjectNameError { get => _subjectNameError; set => SetProperty(ref _subjectNameError, value); }

        public ICommand AddSubjectCommand { get; }
        public ICommand EditSubjectCommand { get; }
        public ICommand DeleteSubjectCommand { get; }
        public ICommand SelectSubjectForEditCommand { get; }

        public ObservableCollection<Teacher> Teachers { get; } = new();
        private Teacher? _selectedTeacher;
        public Teacher? SelectedTeacher { get => _selectedTeacher; set { SetProperty(ref _selectedTeacher, value); } }


        private string _teacherLogin = string.Empty;
        public string TeacherLogin { get => _teacherLogin; set { SetProperty(ref _teacherLogin, value); TeacherLoginError = string.Empty; } }
        private string _teacherPassword = string.Empty;
        public string TeacherPassword { get => _teacherPassword; set { SetProperty(ref _teacherPassword, value); TeacherPasswordError = string.Empty; } }
        private string _teacherFirstName = string.Empty;
        public string TeacherFirstName { get => _teacherFirstName; set { SetProperty(ref _teacherFirstName, value); TeacherFirstNameError = string.Empty; } }
        private string _teacherLastName = string.Empty;
        public string TeacherLastName { get => _teacherLastName; set { SetProperty(ref _teacherLastName, value); TeacherLastNameError = string.Empty; } }
        private bool _isEditingTeacher;
        public bool IsEditingTeacher { get => _isEditingTeacher; set => SetProperty(ref _isEditingTeacher, value); }


        public string TeacherLoginError { get => _teacherLoginError; set => SetProperty(ref _teacherLoginError, value); }
        private string _teacherLoginError = string.Empty;
        public string TeacherPasswordError { get => _teacherPasswordError; set => SetProperty(ref _teacherPasswordError, value); }
        private string _teacherPasswordError = string.Empty;
        public string TeacherFirstNameError { get => _teacherFirstNameError; set => SetProperty(ref _teacherFirstNameError, value); }
        private string _teacherFirstNameError = string.Empty;
        public string TeacherLastNameError { get => _teacherLastNameError; set => SetProperty(ref _teacherLastNameError, value); }
        private string _teacherLastNameError = string.Empty;
        public string TeacherSubjectsError { get => _teacherSubjectsError; set => SetProperty(ref _teacherSubjectsError, value); }
        private string _teacherSubjectsError = string.Empty;

        public ObservableCollection<SelectableItem<Subject>> TeacherSubjectOptions { get; } = new();
        public ObservableCollection<SelectableItem<Class>> TeacherClassOptions { get; } = new();

        public ICommand AddTeacherCommand { get; }
        public ICommand SaveTeacherCommand { get; }
        public ICommand EditTeacherCommand { get; }
        public ICommand DeleteTeacherCommand { get; }
        public ICommand CancelTeacherEditCommand { get; }

        public ObservableCollection<Student> Students { get; } = new();
        private Student? _selectedStudent;
        public Student? SelectedStudent { get => _selectedStudent; set => SetProperty(ref _selectedStudent, value); }

        private string _studentLogin = string.Empty;
        public string StudentLogin { get => _studentLogin; set { SetProperty(ref _studentLogin, value); StudentLoginError = string.Empty; } }
        private string _studentPassword = string.Empty;
        public string StudentPassword { get => _studentPassword; set { SetProperty(ref _studentPassword, value); StudentPasswordError = string.Empty; } }
        private string _studentFirstName = string.Empty;
        public string StudentFirstName { get => _studentFirstName; set { SetProperty(ref _studentFirstName, value); StudentFirstNameError = string.Empty; } }
        private string _studentLastName = string.Empty;
        public string StudentLastName { get => _studentLastName; set { SetProperty(ref _studentLastName, value); StudentLastNameError = string.Empty; } }
        private Class? _studentClass;
        public Class? StudentClass { get => _studentClass; set { SetProperty(ref _studentClass, value); StudentClassError = string.Empty; } }
        private bool _isEditingStudent;
        public bool IsEditingStudent { get => _isEditingStudent; set => SetProperty(ref _isEditingStudent, value); }

        public string StudentLoginError { get => _studentLoginError; set => SetProperty(ref _studentLoginError, value); }
        private string _studentLoginError = string.Empty;
        public string StudentPasswordError { get => _studentPasswordError; set => SetProperty(ref _studentPasswordError, value); }
        private string _studentPasswordError = string.Empty;
        public string StudentFirstNameError { get => _studentFirstNameError; set => SetProperty(ref _studentFirstNameError, value); }
        private string _studentFirstNameError = string.Empty;
        public string StudentLastNameError { get => _studentLastNameError; set => SetProperty(ref _studentLastNameError, value); }
        private string _studentLastNameError = string.Empty;
        public string StudentClassError { get => _studentClassError; set => SetProperty(ref _studentClassError, value); }
        private string _studentClassError = string.Empty;

        public ICommand AddStudentCommand { get; }
        public ICommand SaveStudentCommand { get; }
        public ICommand EditStudentCommand { get; }
        public ICommand DeleteStudentCommand { get; }
        public ICommand CancelStudentEditCommand { get; }

        public ICommand NavigateCommand { get; }

        public AdminViewModel(DatabaseService db)
        {
            _db = db;

            NavigateCommand = new RelayCommand(p => { if (p is string v) { CurrentView = v; LoadCurrentView(); } });

            AddClassCommand = new RelayCommand(_ => ExecuteAddClass());
            EditClassCommand = new RelayCommand(_ => ExecuteEditClass(), _ => SelectedClass != null);
            DeleteClassCommand = new RelayCommand(_ => ExecuteDeleteClass(), _ => SelectedClass != null);
            SelectClassForEditCommand = new RelayCommand(p => { if (p is Class c) { SelectedClass = c; ClassName = c.Name; } });


            AddSubjectCommand = new RelayCommand(_ => ExecuteAddSubject());
            EditSubjectCommand = new RelayCommand(_ => ExecuteEditSubject(), _ => SelectedSubject != null);
            DeleteSubjectCommand = new RelayCommand(_ => ExecuteDeleteSubject(), _ => SelectedSubject != null);
            SelectSubjectForEditCommand = new RelayCommand(p => { if (p is Subject s) { SelectedSubject = s; SubjectName = s.Name; } });

            AddTeacherCommand = new RelayCommand(_ => StartAddTeacher());
            SaveTeacherCommand = new RelayCommand(_ => ExecuteSaveTeacher());
            EditTeacherCommand = new RelayCommand(p => { if (p is Teacher t) StartEditTeacher(t); });
            DeleteTeacherCommand = new RelayCommand(p => { if (p is Teacher t) ExecuteDeleteTeacher(t); });
            CancelTeacherEditCommand = new RelayCommand(_ => { IsEditingTeacher = false; SelectedTeacher = null; ClearTeacherForm(); });


            AddStudentCommand = new RelayCommand(_ => StartAddStudent());
            SaveStudentCommand = new RelayCommand(_ => ExecuteSaveStudent());
            EditStudentCommand = new RelayCommand(p => { if (p is Student s) StartEditStudent(s); });
            DeleteStudentCommand = new RelayCommand(p => { if (p is Student s) ExecuteDeleteStudent(s); });
            CancelStudentEditCommand = new RelayCommand(_ => { IsEditingStudent = false; SelectedStudent = null; ClearStudentForm(); });

            LoadClasses();
            LoadSubjects();
        }

        private void LoadCurrentView()
        {
            switch (CurrentView)
            {
                case "Classes": LoadClasses(); break;
                case "Subjects": LoadSubjects(); break;
                case "Teachers": LoadTeachers(); break;
                case "Students": LoadStudents(); break;
            }
        }

        private void ShowStatus(string msg, bool isError = false)
        {
            StatusMessage = msg;
            IsError = isError;
        }


        public void LoadClasses()
        {
            Classes.Clear();
            foreach (var c in _db.GetAllClasses()) Classes.Add(c);
            SelectedClass = null;
            ClassName = string.Empty;
        }

        private void ExecuteAddClass()
        {
            ClassNameError = string.Empty;
            if (string.IsNullOrWhiteSpace(ClassName)) { ClassNameError = "Nazwa klasy nie może być pusta."; return; }
            if (_db.ClassNameExists(ClassName.Trim())) { ClassNameError = "Klasa o tej nazwie już istnieje."; return; }
            try
            {
                _db.AddClass(ClassName.Trim());
                ClassName = string.Empty;
                LoadClasses();
                ShowStatus("Klasa dodana pomyślnie.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteEditClass()
        {
            if (SelectedClass == null) return;
            ClassNameError = string.Empty;
            if (string.IsNullOrWhiteSpace(ClassName)) { ClassNameError = "Nazwa klasy nie może być pusta."; return; }
            if (_db.ClassNameExists(ClassName.Trim(), SelectedClass.Id)) { ClassNameError = "Klasa o tej nazwie już istnieje."; return; }
            try
            {
                _db.UpdateClass(SelectedClass.Id, ClassName.Trim());
                SelectedClass = null;
                ClassName = string.Empty;
                LoadClasses();
                ShowStatus("Klasa zaktualizowana.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteDeleteClass()
        {
            if (SelectedClass == null) return;
            try
            {
                _db.DeleteClass(SelectedClass.Id);
                LoadClasses();
                ShowStatus("Klasa usunięta.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        public void LoadSubjects()
        {
            Subjects.Clear();
            foreach (var s in _db.GetAllSubjects()) Subjects.Add(s);
            SelectedSubject = null;
            SubjectName = string.Empty;
        }

        private void ExecuteAddSubject()
        {
            SubjectNameError = string.Empty;
            if (string.IsNullOrWhiteSpace(SubjectName)) { SubjectNameError = "Nazwa przedmiotu nie może być pusta."; return; }
            if (_db.SubjectNameExists(SubjectName.Trim())) { SubjectNameError = "Przedmiot o tej nazwie już istnieje."; return; }
            try
            {
                _db.AddSubject(SubjectName.Trim());
                SubjectName = string.Empty;
                LoadSubjects();
                ShowStatus("Przedmiot dodany pomyślnie.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteEditSubject()
        {
            if (SelectedSubject == null) return;
            SubjectNameError = string.Empty;
            if (string.IsNullOrWhiteSpace(SubjectName)) { SubjectNameError = "Nazwa przedmiotu nie może być pusta."; return; }
            if (_db.SubjectNameExists(SubjectName.Trim(), SelectedSubject.Id)) { SubjectNameError = "Przedmiot o tej nazwie już istnieje."; return; }
            try
            {
                _db.UpdateSubject(SelectedSubject.Id, SubjectName.Trim());
                SelectedSubject = null;
                SubjectName = string.Empty;
                LoadSubjects();
                ShowStatus("Przedmiot zaktualizowany.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteDeleteSubject()
        {
            if (SelectedSubject == null) return;
            try
            {
                _db.DeleteSubject(SelectedSubject.Id);
                LoadSubjects();
                ShowStatus("Przedmiot usunięty.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        public void LoadTeachers()
        {
            Teachers.Clear();
            foreach (var t in _db.GetAllTeachers()) Teachers.Add(t);
        }

        private void RefreshTeacherOptions()
        {
            TeacherSubjectOptions.Clear();
            foreach (var s in _db.GetAllSubjects()) TeacherSubjectOptions.Add(new SelectableItem<Subject>(s));
            TeacherClassOptions.Clear();
            foreach (var c in _db.GetAllClasses()) TeacherClassOptions.Add(new SelectableItem<Class>(c));
        }

        private void StartAddTeacher()
        {
            SelectedTeacher = null;
            IsEditingTeacher = true;
            ClearTeacherForm();
            RefreshTeacherOptions();
        }

        private void StartEditTeacher(Teacher teacher)
        {
            SelectedTeacher = teacher;
            IsEditingTeacher = true;
            TeacherLogin = teacher.Login;
            TeacherFirstName = teacher.FirstName;
            TeacherLastName = teacher.LastName;
            TeacherPassword = string.Empty;
            RefreshTeacherOptions();

            var assignedSubjects = _db.GetTeacherSubjects(teacher.Id).Select(s => s.Id).ToHashSet();
            foreach (var item in TeacherSubjectOptions)
                item.IsSelected = assignedSubjects.Contains(item.Item.Id);

            var assignedClasses = _db.GetTeacherClasses(teacher.Id).Select(c => c.Id).ToHashSet();
            foreach (var item in TeacherClassOptions)
                item.IsSelected = assignedClasses.Contains(item.Item.Id);
        }

        private void ExecuteSaveTeacher()
        {
            bool valid = true;
            TeacherLoginError = string.Empty; TeacherPasswordError = string.Empty;
            TeacherFirstNameError = string.Empty; TeacherLastNameError = string.Empty;
            TeacherSubjectsError = string.Empty;

            if (string.IsNullOrWhiteSpace(TeacherLogin)) { TeacherLoginError = "Login nie może być pusty."; valid = false; }
            else if (SelectedTeacher == null && _db.LoginExists(TeacherLogin.Trim())) { TeacherLoginError = "Login jest już zajęty."; valid = false; }

            if (SelectedTeacher == null && (string.IsNullOrEmpty(TeacherPassword) || TeacherPassword.Length < 6))
            { TeacherPasswordError = "Hasło musi mieć min. 6 znaków."; valid = false; }
            else if (SelectedTeacher != null && !string.IsNullOrEmpty(TeacherPassword) && TeacherPassword.Length < 6)
            { TeacherPasswordError = "Nowe hasło musi mieć min. 6 znaków."; valid = false; }

            if (string.IsNullOrWhiteSpace(TeacherFirstName)) { TeacherFirstNameError = "Imię nie może być puste."; valid = false; }
            if (string.IsNullOrWhiteSpace(TeacherLastName)) { TeacherLastNameError = "Nazwisko nie może być puste."; valid = false; }

            var selectedSubjects = TeacherSubjectOptions.Where(i => i.IsSelected).Select(i => i.Item.Id).ToList();
            if (selectedSubjects.Count == 0) { TeacherSubjectsError = "Wybierz co najmniej jeden przedmiot."; valid = false; }
            if (!valid) return;

            var selectedClasses = TeacherClassOptions.Where(i => i.IsSelected).Select(i => i.Item.Id).ToList();

            try
            {
                if (SelectedTeacher == null)
                {
                    _db.CreateTeacher(TeacherLogin.Trim(), TeacherPassword, TeacherFirstName.Trim(),
                        TeacherLastName.Trim(), selectedSubjects, selectedClasses);
                    ShowStatus("Nauczyciel dodany pomyślnie.");
                }
                else
                {
                    _db.UpdateTeacher(SelectedTeacher.Id, TeacherFirstName.Trim(), TeacherLastName.Trim(),
                        selectedSubjects, selectedClasses,
                        string.IsNullOrEmpty(TeacherPassword) ? null : TeacherPassword);
                    ShowStatus("Dane nauczyciela zaktualizowane.");
                }
                IsEditingTeacher = false;
                SelectedTeacher = null;
                ClearTeacherForm();
                LoadTeachers();
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteDeleteTeacher(Teacher teacher)
        {
            try
            {
                _db.DeleteTeacher(teacher.UserId);
                LoadTeachers();
                ShowStatus("Nauczyciel usunięty.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ClearTeacherForm()
        {
            TeacherLogin = string.Empty; TeacherPassword = string.Empty;
            TeacherFirstName = string.Empty; TeacherLastName = string.Empty;
            TeacherLoginError = string.Empty; TeacherPasswordError = string.Empty;
            TeacherFirstNameError = string.Empty; TeacherLastNameError = string.Empty;
            TeacherSubjectsError = string.Empty;
        }

        public void LoadStudents()
        {
            Students.Clear();
            foreach (var s in _db.GetAllStudents()) Students.Add(s);
        }

        private void StartAddStudent()
        {
            SelectedStudent = null;
            IsEditingStudent = true;
            ClearStudentForm();
            if (Classes.Count == 0) LoadClasses();
        }

        private void StartEditStudent(Student student)
        {
            SelectedStudent = student;
            IsEditingStudent = true;
            StudentLogin = string.Empty;
            StudentFirstName = student.FirstName;
            StudentLastName = student.LastName;
            StudentPassword = string.Empty;
            if (Classes.Count == 0) LoadClasses();
            StudentClass = Classes.FirstOrDefault(c => c.Id == student.ClassId);
        }

        private void ExecuteSaveStudent()
        {
            bool valid = true;
            StudentLoginError = string.Empty; StudentPasswordError = string.Empty;
            StudentFirstNameError = string.Empty; StudentLastNameError = string.Empty;
            StudentClassError = string.Empty;

            if (SelectedStudent == null)
            {
                if (string.IsNullOrWhiteSpace(StudentLogin)) { StudentLoginError = "Login nie może być pusty."; valid = false; }
                else if (_db.LoginExists(StudentLogin.Trim())) { StudentLoginError = "Login jest już zajęty."; valid = false; }
                if (string.IsNullOrEmpty(StudentPassword) || StudentPassword.Length < 6) { StudentPasswordError = "Hasło musi mieć min. 6 znaków."; valid = false; }
            }
            else
            {
                if (!string.IsNullOrEmpty(StudentPassword) && StudentPassword.Length < 6) { StudentPasswordError = "Nowe hasło musi mieć min. 6 znaków."; valid = false; }
            }

            if (string.IsNullOrWhiteSpace(StudentFirstName)) { StudentFirstNameError = "Imię nie może być puste."; valid = false; }
            if (string.IsNullOrWhiteSpace(StudentLastName)) { StudentLastNameError = "Nazwisko nie może być puste."; valid = false; }
            if (StudentClass == null) { StudentClassError = "Wybierz klasę."; valid = false; }
            if (!valid) return;

            try
            {
                if (SelectedStudent == null)
                {
                    _db.CreateStudent(StudentLogin.Trim(), StudentPassword, StudentFirstName.Trim(),
                        StudentLastName.Trim(), StudentClass!.Id);
                    ShowStatus("Uczeń dodany pomyślnie.");
                }
                else
                {
                    _db.UpdateStudent(SelectedStudent.Id, StudentFirstName.Trim(), StudentLastName.Trim(),
                        StudentClass!.Id, string.IsNullOrEmpty(StudentPassword) ? null : StudentPassword);
                    ShowStatus("Dane ucznia zaktualizowane.");
                }
                IsEditingStudent = false;
                SelectedStudent = null;
                ClearStudentForm();
                LoadStudents();
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ExecuteDeleteStudent(Student student)
        {
            try
            {
                _db.DeleteStudent(student.UserId);
                LoadStudents();
                ShowStatus("Uczeń usunięty.");
            }
            catch (Exception ex) { ShowStatus($"Błąd: {ex.Message}", true); }
        }

        private void ClearStudentForm()
        {
            StudentLogin = string.Empty; StudentPassword = string.Empty;
            StudentFirstName = string.Empty; StudentLastName = string.Empty; StudentClass = null;
            StudentLoginError = string.Empty; StudentPasswordError = string.Empty;
            StudentFirstNameError = string.Empty; StudentLastNameError = string.Empty; StudentClassError = string.Empty;
        }
    }
}
