using System.ComponentModel.DataAnnotations;

namespace Registration.Models
{
    public class Enrollment
    {
        public Guid EnrollmentId { get; set; }

        public Guid StudentId { get; set; }

        public Guid CourseId { get; set; }

        [Required]
        public string Semester { get; set; }

        [Range(1.00, 5.00)]
        public double Grade { get; set; }
    }
}
