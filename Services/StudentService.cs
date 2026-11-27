using StudentManagement.Models;

namespace StudentManagement.Services
{
    /// <summary>
    /// In-memory, thread-safe implementation. Registered as a singleton so data
    /// lives as long as the application runs.
    /// </summary>
    public class StudentService : IStudentService
    {
        private readonly object _lock = new();
        private int _nextId = 5;

        private readonly List<Student> _students =
        [
            new(1, "Aarav Sharma",   "aarav.sharma@gmail.com", "Computer Engineering",   21),
            new(2, "Diya Mehta",     "diya.mehta@gmail.com",   "Information Technology", 20),
            new(3, "Rohan Verma",    "rohan.verma@gmail.com",  "Mechanical Engineering", 22),
            new(4, "Sneha Kulkarni", "sneha.k@gmail.com",      "Electrical Engineering", 21)
        ];

        public IReadOnlyList<Student> GetAll(string? search = null)
        {
            lock (_lock)
            {
                IEnumerable<Student> query = _students;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    query = query.Where(s =>
                        s.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                        s.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                        s.Course.Contains(term, StringComparison.OrdinalIgnoreCase));
                }

                return query.OrderBy(s => s.Id).ToList();
            }
        }

        public Student? GetById(int id)
        {
            lock (_lock)
            {
                return _students.FirstOrDefault(s => s.Id == id);
            }
        }

        public bool EmailExists(string email, int? ignoreId = null)
        {
            lock (_lock)
            {
                return _students.Any(s =>
                    s.Id != ignoreId &&
                    string.Equals(s.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        public Student Add(StudentRequest request)
        {
            lock (_lock)
            {
                var student = new Student(
                    _nextId++,
                    request.Name.Trim(),
                    request.Email.Trim(),
                    request.Course.Trim(),
                    request.Age);

                _students.Add(student);
                return student;
            }
        }

        public Student? Update(int id, StudentRequest request)
        {
            lock (_lock)
            {
                var index = _students.FindIndex(s => s.Id == id);
                if (index < 0) return null;

                var updated = new Student(
                    id,
                    request.Name.Trim(),
                    request.Email.Trim(),
                    request.Course.Trim(),
                    request.Age);

                _students[index] = updated;
                return updated;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                return _students.RemoveAll(s => s.Id == id) > 0;
            }
        }
    }
}
