using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    /// <summary>
    /// Payload accepted by POST and PUT. The Id is never taken from the client;
    /// the server generates it.
    /// </summary>
    public class StudentRequest
    {
        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(150, ErrorMessage = "Email can be at most 150 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is required")]
        [StringLength(100, ErrorMessage = "Course can be at most 100 characters")]
        public string Course { get; set; } = string.Empty;

        [Range(16, 60, ErrorMessage = "Age must be between 16 and 60")]
        public int Age { get; set; }
    }
}
