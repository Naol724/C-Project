using HULibraryMvc.Models;

namespace HULibraryMvc.Services
{
    public class StudentStore
    {
        private readonly List<Student> _students = new()
        {
            new Student { Id = 1, FullName = "Abebe Kebede", StudentId = "STU001", Email = "abebe@example.com", PhoneNumber = "0911000001", Department = "Computer Science", Year = 2, Gender = "Male", Address = "Addis Ababa" },
            new Student { Id = 2, FullName = "Tigist Alemu", StudentId = "STU002", Email = "tigist@example.com", PhoneNumber = "0911000002", Department = "Electrical Engineering", Year = 3, Gender = "Female", Address = "Hawassa" }
        };

        private int _nextId = 3;

        public List<Student> GetAll() => _students.OrderBy(s => s.Id).ToList();

        public List<Student> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();
            var q = query.Trim().ToLower();
            return _students.Where(s => s.FullName.ToLower().Contains(q) || s.StudentId.ToLower().Contains(q)).OrderBy(s => s.Id).ToList();
        }

        public Student? GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

        public bool StudentIdExists(string studentId, int excludeId = 0) =>
            _students.Any(s => s.StudentId.ToLower() == studentId.ToLower() && s.Id != excludeId);

        public void Add(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
        }

        public bool Update(Student updated)
        {
            var existing = GetById(updated.Id);
            if (existing == null) return false;
            existing.FullName = updated.FullName;
            existing.StudentId = updated.StudentId;
            existing.Email = updated.Email;
            existing.PhoneNumber = updated.PhoneNumber;
            existing.Department = updated.Department;
            existing.Year = updated.Year;
            existing.Gender = updated.Gender;
            existing.Address = updated.Address;
            return true;
        }

        public bool Delete(int id)
        {
            var student = GetById(id);
            if (student == null) return false;
            _students.Remove(student);
            return true;
        }

        public int TotalCount() => _students.Count;

        public Dictionary<string, int> CountByDepartment() =>
            _students.GroupBy(s => s.Department).ToDictionary(g => g.Key, g => g.Count());
    }
}
