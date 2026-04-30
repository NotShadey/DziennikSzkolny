using Microsoft.Data.Sqlite;
using DziennikSzkolny.Models;
using System.IO;

namespace DziennikSzkolny.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DziennikSzkolny", "dziennik.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            return conn;
        }

        private void InitializeDatabase()
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Classes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );
                CREATE TABLE IF NOT EXISTS Subjects (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );
                CREATE TABLE IF NOT EXISTS Teachers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL UNIQUE,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    ClassId INTEGER NOT NULL,
                    UserId INTEGER NOT NULL UNIQUE,
                    FOREIGN KEY (ClassId) REFERENCES Classes(Id),
                    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS TeacherSubjects (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TeacherId INTEGER NOT NULL,
                    SubjectId INTEGER NOT NULL,
                    UNIQUE(TeacherId, SubjectId),
                    FOREIGN KEY (TeacherId) REFERENCES Teachers(Id) ON DELETE CASCADE,
                    FOREIGN KEY (SubjectId) REFERENCES Subjects(Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS TeacherClasses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TeacherId INTEGER NOT NULL,
                    ClassId INTEGER NOT NULL,
                    UNIQUE(TeacherId, ClassId),
                    FOREIGN KEY (TeacherId) REFERENCES Teachers(Id) ON DELETE CASCADE,
                    FOREIGN KEY (ClassId) REFERENCES Classes(Id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Grades (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER NOT NULL,
                    SubjectId INTEGER NOT NULL,
                    TeacherId INTEGER NOT NULL,
                    Value INTEGER NOT NULL CHECK(Value BETWEEN 1 AND 6),
                    Date TEXT NOT NULL,
                    FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
                    FOREIGN KEY (SubjectId) REFERENCES Subjects(Id),
                    FOREIGN KEY (TeacherId) REFERENCES Teachers(Id)
                );
            ";
            cmd.ExecuteNonQuery();
            SeedAdminIfNeeded(conn);
        }

        private void SeedAdminIfNeeded(SqliteConnection conn)
        {
            using var check = conn.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Users WHERE Role='Admin'";
            long count = (long)(check.ExecuteScalar() ?? 0L);
            if (count == 0)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Users (Login, PasswordHash, Role) VALUES ('admin', @hash, 'Admin')";
                cmd.Parameters.AddWithValue("@hash", BCrypt.Net.BCrypt.HashPassword("admin123"));
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== AUTH ====================
        public User? Authenticate(string login, string password)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Login, PasswordHash, Role FROM Users WHERE Login = @login";
            cmd.Parameters.AddWithValue("@login", login);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var user = new User
                {
                    Id = reader.GetInt32(0),
                    Login = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3)
                };
                if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                    return user;
            }
            return null;
        }

        // ==================== USERS ====================
        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Login, Role FROM Users ORDER BY Role, Login";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                users.Add(new User { Id = reader.GetInt32(0), Login = reader.GetString(1), Role = reader.GetString(2) });
            return users;
        }

        public bool LoginExists(string login, int excludeId = 0)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Login=@login AND Id != @id";
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return (long)(cmd.ExecuteScalar() ?? 0L) > 0;
        }

        public void DeleteUser(int userId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUserPassword(int userId, string newPasswordHash)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET PasswordHash=@hash WHERE Id=@id";
            cmd.Parameters.AddWithValue("@hash", newPasswordHash);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // ==================== CLASSES ====================
        public List<Class> GetAllClasses()
        {
            var list = new List<Class>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name FROM Classes ORDER BY Name";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Class { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        }

        public int AddClass(string name)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Classes (Name) VALUES (@name); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@name", name);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateClass(int id, string name)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Classes SET Name=@name WHERE Id=@id";
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteClass(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Classes WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public bool ClassNameExists(string name, int excludeId = 0)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Classes WHERE Name=@name AND Id!=@id";
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return (long)(cmd.ExecuteScalar() ?? 0L) > 0;
        }

        // ==================== SUBJECTS ====================
        public List<Subject> GetAllSubjects()
        {
            var list = new List<Subject>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name FROM Subjects ORDER BY Name";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Subject { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        }

        public int AddSubject(string name)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Subjects (Name) VALUES (@name); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@name", name);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateSubject(int id, string name)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Subjects SET Name=@name WHERE Id=@id";
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteSubject(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Subjects WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public bool SubjectNameExists(string name, int excludeId = 0)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Subjects WHERE Name=@name AND Id!=@id";
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return (long)(cmd.ExecuteScalar() ?? 0L) > 0;
        }

        // ==================== TEACHERS ====================
        public List<Teacher> GetAllTeachers()
        {
            var list = new List<Teacher>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT t.Id, t.UserId, t.FirstName, t.LastName, u.Login
                                FROM Teachers t JOIN Users u ON t.UserId = u.Id ORDER BY t.LastName";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Teacher
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    FirstName = reader.GetString(2),
                    LastName = reader.GetString(3),
                    Login = reader.GetString(4)
                });
            return list;
        }

        public Teacher? GetTeacherByUserId(int userId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT t.Id, t.UserId, t.FirstName, t.LastName, u.Login
                                FROM Teachers t JOIN Users u ON t.UserId = u.Id WHERE t.UserId=@uid";
            cmd.Parameters.AddWithValue("@uid", userId);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return new Teacher
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    FirstName = reader.GetString(2),
                    LastName = reader.GetString(3),
                    Login = reader.GetString(4)
                };
            return null;
        }

        public int CreateTeacher(string login, string password, string firstName, string lastName,
            List<int> subjectIds, List<int> classIds)
        {
            using var conn = GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(password);
                using var userCmd = conn.CreateCommand();
                userCmd.Transaction = tx;
                userCmd.CommandText = "INSERT INTO Users (Login, PasswordHash, Role) VALUES (@l, @p, 'Teacher'); SELECT last_insert_rowid();";
                userCmd.Parameters.AddWithValue("@l", login);
                userCmd.Parameters.AddWithValue("@p", hash);
                int userId = Convert.ToInt32(userCmd.ExecuteScalar());

                using var teacherCmd = conn.CreateCommand();
                teacherCmd.Transaction = tx;
                teacherCmd.CommandText = "INSERT INTO Teachers (UserId, FirstName, LastName) VALUES (@uid, @fn, @ln); SELECT last_insert_rowid();";
                teacherCmd.Parameters.AddWithValue("@uid", userId);
                teacherCmd.Parameters.AddWithValue("@fn", firstName);
                teacherCmd.Parameters.AddWithValue("@ln", lastName);
                int teacherId = Convert.ToInt32(teacherCmd.ExecuteScalar());

                foreach (var sid in subjectIds)
                {
                    using var sc = conn.CreateCommand();
                    sc.Transaction = tx;
                    sc.CommandText = "INSERT OR IGNORE INTO TeacherSubjects (TeacherId, SubjectId) VALUES (@tid, @sid)";
                    sc.Parameters.AddWithValue("@tid", teacherId);
                    sc.Parameters.AddWithValue("@sid", sid);
                    sc.ExecuteNonQuery();
                }
                foreach (var cid in classIds)
                {
                    using var cc = conn.CreateCommand();
                    cc.Transaction = tx;
                    cc.CommandText = "INSERT OR IGNORE INTO TeacherClasses (TeacherId, ClassId) VALUES (@tid, @cid)";
                    cc.Parameters.AddWithValue("@tid", teacherId);
                    cc.Parameters.AddWithValue("@cid", cid);
                    cc.ExecuteNonQuery();
                }
                tx.Commit();
                return teacherId;
            }
            catch { tx.Rollback(); throw; }
        }

        public void UpdateTeacher(int teacherId, string firstName, string lastName,
            List<int> subjectIds, List<int> classIds, string? newPassword = null)
        {
            using var conn = GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using var tc = conn.CreateCommand();
                tc.Transaction = tx;
                tc.CommandText = "UPDATE Teachers SET FirstName=@fn, LastName=@ln WHERE Id=@id";
                tc.Parameters.AddWithValue("@fn", firstName);
                tc.Parameters.AddWithValue("@ln", lastName);
                tc.Parameters.AddWithValue("@id", teacherId);
                tc.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(newPassword))
                {
                    using var uc = conn.CreateCommand();
                    uc.Transaction = tx;
                    uc.CommandText = "UPDATE Users SET PasswordHash=@h WHERE Id=(SELECT UserId FROM Teachers WHERE Id=@tid)";
                    uc.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(newPassword));
                    uc.Parameters.AddWithValue("@tid", teacherId);
                    uc.ExecuteNonQuery();
                }

                using var del1 = conn.CreateCommand();
                del1.Transaction = tx;
                del1.CommandText = "DELETE FROM TeacherSubjects WHERE TeacherId=@tid";
                del1.Parameters.AddWithValue("@tid", teacherId);
                del1.ExecuteNonQuery();

                using var del2 = conn.CreateCommand();
                del2.Transaction = tx;
                del2.CommandText = "DELETE FROM TeacherClasses WHERE TeacherId=@tid";
                del2.Parameters.AddWithValue("@tid", teacherId);
                del2.ExecuteNonQuery();

                foreach (var sid in subjectIds)
                {
                    using var sc = conn.CreateCommand();
                    sc.Transaction = tx;
                    sc.CommandText = "INSERT OR IGNORE INTO TeacherSubjects (TeacherId, SubjectId) VALUES (@tid, @sid)";
                    sc.Parameters.AddWithValue("@tid", teacherId);
                    sc.Parameters.AddWithValue("@sid", sid);
                    sc.ExecuteNonQuery();
                }
                foreach (var cid in classIds)
                {
                    using var cc = conn.CreateCommand();
                    cc.Transaction = tx;
                    cc.CommandText = "INSERT OR IGNORE INTO TeacherClasses (TeacherId, ClassId) VALUES (@tid, @cid)";
                    cc.Parameters.AddWithValue("@tid", teacherId);
                    cc.Parameters.AddWithValue("@cid", cid);
                    cc.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public void DeleteTeacher(int userId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public List<Subject> GetTeacherSubjects(int teacherId)
        {
            var list = new List<Subject>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT s.Id, s.Name FROM Subjects s
                                JOIN TeacherSubjects ts ON s.Id=ts.SubjectId
                                WHERE ts.TeacherId=@tid ORDER BY s.Name";
            cmd.Parameters.AddWithValue("@tid", teacherId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Subject { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        }

        public List<Class> GetTeacherClasses(int teacherId)
        {
            var list = new List<Class>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT c.Id, c.Name FROM Classes c
                                JOIN TeacherClasses tc ON c.Id=tc.ClassId
                                WHERE tc.TeacherId=@tid ORDER BY c.Name";
            cmd.Parameters.AddWithValue("@tid", teacherId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Class { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        }

        // ==================== STUDENTS ====================
        public List<Student> GetAllStudents()
        {
            var list = new List<Student>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT s.Id, s.FirstName, s.LastName, s.ClassId, s.UserId, c.Name
                                FROM Students s JOIN Classes c ON s.ClassId=c.Id ORDER BY s.LastName";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Student
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    ClassId = reader.GetInt32(3),
                    UserId = reader.GetInt32(4),
                    ClassName = reader.GetString(5)
                });
            return list;
        }

        public List<Student> GetStudentsByClass(int classId)
        {
            var list = new List<Student>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT s.Id, s.FirstName, s.LastName, s.ClassId, s.UserId, c.Name
                                FROM Students s JOIN Classes c ON s.ClassId=c.Id
                                WHERE s.ClassId=@cid ORDER BY s.LastName";
            cmd.Parameters.AddWithValue("@cid", classId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Student
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    ClassId = reader.GetInt32(3),
                    UserId = reader.GetInt32(4),
                    ClassName = reader.GetString(5)
                });
            return list;
        }

        public Student? GetStudentByUserId(int userId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT s.Id, s.FirstName, s.LastName, s.ClassId, s.UserId, c.Name
                                FROM Students s JOIN Classes c ON s.ClassId=c.Id WHERE s.UserId=@uid";
            cmd.Parameters.AddWithValue("@uid", userId);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return new Student
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    ClassId = reader.GetInt32(3),
                    UserId = reader.GetInt32(4),
                    ClassName = reader.GetString(5)
                };
            return null;
        }

        public int CreateStudent(string login, string password, string firstName, string lastName, int classId)
        {
            using var conn = GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(password);
                using var userCmd = conn.CreateCommand();
                userCmd.Transaction = tx;
                userCmd.CommandText = "INSERT INTO Users (Login, PasswordHash, Role) VALUES (@l, @p, 'Student'); SELECT last_insert_rowid();";
                userCmd.Parameters.AddWithValue("@l", login);
                userCmd.Parameters.AddWithValue("@p", hash);
                int userId = Convert.ToInt32(userCmd.ExecuteScalar());

                using var stuCmd = conn.CreateCommand();
                stuCmd.Transaction = tx;
                stuCmd.CommandText = "INSERT INTO Students (FirstName, LastName, ClassId, UserId) VALUES (@fn, @ln, @cid, @uid); SELECT last_insert_rowid();";
                stuCmd.Parameters.AddWithValue("@fn", firstName);
                stuCmd.Parameters.AddWithValue("@ln", lastName);
                stuCmd.Parameters.AddWithValue("@cid", classId);
                stuCmd.Parameters.AddWithValue("@uid", userId);
                int studentId = Convert.ToInt32(stuCmd.ExecuteScalar());

                tx.Commit();
                return studentId;
            }
            catch { tx.Rollback(); throw; }
        }

        public void UpdateStudent(int studentId, string firstName, string lastName, int classId, string? newPassword = null)
        {
            using var conn = GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using var sc = conn.CreateCommand();
                sc.Transaction = tx;
                sc.CommandText = "UPDATE Students SET FirstName=@fn, LastName=@ln, ClassId=@cid WHERE Id=@id";
                sc.Parameters.AddWithValue("@fn", firstName);
                sc.Parameters.AddWithValue("@ln", lastName);
                sc.Parameters.AddWithValue("@cid", classId);
                sc.Parameters.AddWithValue("@id", studentId);
                sc.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(newPassword))
                {
                    using var uc = conn.CreateCommand();
                    uc.Transaction = tx;
                    uc.CommandText = "UPDATE Users SET PasswordHash=@h WHERE Id=(SELECT UserId FROM Students WHERE Id=@sid)";
                    uc.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(newPassword));
                    uc.Parameters.AddWithValue("@sid", studentId);
                    uc.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public void DeleteStudent(int userId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // ==================== GRADES ====================
        public List<Grade> GetGradesByStudentAndClass(int classId, int? subjectId = null)
        {
            var list = new List<Grade>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            string filter = subjectId.HasValue ? "AND g.SubjectId=@sid" : "";
            cmd.CommandText = $@"SELECT g.Id, g.StudentId, g.SubjectId, g.TeacherId, g.Value, g.Date,
                                    s.FirstName || ' ' || s.LastName,
                                    sub.Name,
                                    t.FirstName || ' ' || t.LastName
                                FROM Grades g
                                JOIN Students s ON g.StudentId=s.Id
                                JOIN Subjects sub ON g.SubjectId=sub.Id
                                JOIN Teachers t ON g.TeacherId=t.Id
                                WHERE s.ClassId=@cid {filter}
                                ORDER BY s.LastName, sub.Name, g.Date";
            cmd.Parameters.AddWithValue("@cid", classId);
            if (subjectId.HasValue) cmd.Parameters.AddWithValue("@sid", subjectId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Grade
                {
                    Id = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2),
                    TeacherId = reader.GetInt32(3),
                    Value = reader.GetInt32(4),
                    Date = DateTime.Parse(reader.GetString(5)),
                    StudentName = reader.GetString(6),
                    SubjectName = reader.GetString(7),
                    TeacherName = reader.GetString(8)
                });
            return list;
        }

        public List<Grade> GetGradesByStudent(int studentId)
        {
            var list = new List<Grade>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT g.Id, g.StudentId, g.SubjectId, g.TeacherId, g.Value, g.Date,
                                    s.FirstName || ' ' || s.LastName, sub.Name, t.FirstName || ' ' || t.LastName
                                FROM Grades g
                                JOIN Students s ON g.StudentId=s.Id
                                JOIN Subjects sub ON g.SubjectId=sub.Id
                                JOIN Teachers t ON g.TeacherId=t.Id
                                WHERE g.StudentId=@sid ORDER BY sub.Name, g.Date";
            cmd.Parameters.AddWithValue("@sid", studentId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new Grade
                {
                    Id = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2),
                    TeacherId = reader.GetInt32(3),
                    Value = reader.GetInt32(4),
                    Date = DateTime.Parse(reader.GetString(5)),
                    StudentName = reader.GetString(6),
                    SubjectName = reader.GetString(7),
                    TeacherName = reader.GetString(8)
                });
            return list;
        }

        public int AddGrade(int studentId, int subjectId, int teacherId, int value, DateTime date)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Grades (StudentId, SubjectId, TeacherId, Value, Date)
                                VALUES (@sid, @subid, @tid, @val, @date); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@sid", studentId);
            cmd.Parameters.AddWithValue("@subid", subjectId);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            cmd.Parameters.AddWithValue("@val", value);
            cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateGrade(int gradeId, int value, DateTime date)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Grades SET Value=@val, Date=@date WHERE Id=@id";
            cmd.Parameters.AddWithValue("@val", value);
            cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@id", gradeId);
            cmd.ExecuteNonQuery();
        }

        public void DeleteGrade(int gradeId)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Grades WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", gradeId);
            cmd.ExecuteNonQuery();
        }
    }
}
