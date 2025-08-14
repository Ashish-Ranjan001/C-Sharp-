using System.ComponentModel.DataAnnotations;

namespace ConstructorPractice.Modals
{
    public class EmployeeModal
    {
        [Required]
        public int id { get; set; }

        [Required]
        [StringLength(100,MinimumLength =10)]
        public string? FullName { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public string? Department { get; set; }

        [Required]
        [Range(0,100)]
        public int Age { get; set; }
        [Required]
        public DateOnly Doj { get; set; }

    }
}
