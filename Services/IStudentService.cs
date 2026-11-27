using StudentManagement.Models;

namespace StudentManagement.Services
{
    /// <summary>
    /// Business-logic contract for student records. The controller depends on
    /// this interface only, so the storage can later be swapped for a database.
    /// </summary>
    public interface IStudentService
    {
        IReadOnlyList<Student> GetAll(string? search = null);
        Student? GetById(int id);
        bool EmailExists(string email, int? ignoreId = null);
        Student Add(StudentRequest request);
        Student? Update(int id, StudentRequest request);
        bool Delete(int id);
    }
}
