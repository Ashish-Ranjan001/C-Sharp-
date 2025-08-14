using System.ComponentModel.DataAnnotations;

namespace AssignmentFinal.Models
{
    public class EmployeesModel
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }=string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }=string.Empty;

        [Key]
        [Required]
        [StringLength(100)]
        public string Email { get; set; }=string.Empty;

        [Required]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;

        public long PhoneNumber { get; set; } 

        public DateTime HireDate { get; set; }

        public string Role { get; set; } = "User";

    }
}
