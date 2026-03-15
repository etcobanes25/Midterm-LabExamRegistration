using System.ComponentModel.DataAnnotations;

namespace Registration.Models
{
    public class Department
    {
        public Guid DepartmentId { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public string Office { get; set; }
    }
}
