namespace StudentManagement.Models
{
    /// <summary>
    /// Student record stored by the API (immutable; updates create a new copy).
    /// </summary>
    public record Student(
        int Id,
        string Name,
        string Email,
        string Course,
        int Age);
}
