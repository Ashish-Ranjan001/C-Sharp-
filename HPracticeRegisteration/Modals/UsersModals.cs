using System.ComponentModel.DataAnnotations;

namespace HPracticeRegisteration.Modals
{
    public class UsersModals
    {
        [Required]
        [Range(1,100)]
        public int Id { get; set; }

        [Required]
        public string? FirstName { get; set; };

        [Required]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int Password { get; set; }

        [Required]
        [Phone]
        public int PhoneNumber { get; set; }

    }
}
