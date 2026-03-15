using System.ComponentModel.DataAnnotations;

namespace Registration.Models
{
    public class Section
    {
        public Guid SectionId { get; set; }

        [Required]
        public string SectionCode { get; set; }

        public Guid CourseId { get; set; }

        public Guid InstructorId { get; set; }

        [Required]
        public string Room { get; set; }

        [Required]
        public string Schedule { get; set; }
    }
}
