using System.ComponentModel.DataAnnotations;

namespace Registration.Models
{
    public class Instructor
    {
        public Guid InstructorId { get; set; }

        [Required]
        public string EmployeeNo { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
