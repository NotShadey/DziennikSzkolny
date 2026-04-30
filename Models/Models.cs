namespace DziennikSzkolny.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int ClassId { get; set; }
        public int UserId { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string ClassName { get; set; } = string.Empty;
    }

    public class Teacher
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
    }

    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public class TeacherSubject
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
    }

    public class TeacherClass
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }

    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public int Value { get; set; }
        public DateTime Date { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
    }

    public class SubjectGrades
    {
        public string SubjectName { get; set; } = string.Empty;
        public List<Grade> Grades { get; set; } = new();
        public double Average => Grades.Count > 0 ? Grades.Average(g => g.Value) : 0;
        public int Min => Grades.Count > 0 ? Grades.Min(g => g.Value) : 0;
        public int Max => Grades.Count > 0 ? Grades.Max(g => g.Value) : 0;
        public int Range => Max - Min;
        public double Median => CalculateMedian();
        public double Mode => CalculateMode();
        public double Variance => CalculateVariance();
        public double StdDev => Math.Sqrt(Variance);

        private double CalculateMedian()
        {
            if (Grades.Count == 0) return 0;
            var sorted = Grades.Select(g => g.Value).OrderBy(v => v).ToList();
            int mid = sorted.Count / 2;
            return sorted.Count % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2.0 : sorted[mid];
        }

        private double CalculateMode()
        {
            if (Grades.Count == 0) return 0;
            return Grades.GroupBy(g => g.Value)
                         .OrderByDescending(g => g.Count())
                         .First().Key;
        }

        private double CalculateVariance()
        {
            if (Grades.Count == 0) return 0;
            double avg = Average;
            return Grades.Average(g => Math.Pow(g.Value - avg, 2));
        }
    }
}
