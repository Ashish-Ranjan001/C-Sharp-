using System.ComponentModel.DataAnnotations;

namespace SelfPractice.Modals
{
    public class RegisterUIModal
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        [Key]
        public string Email { get; set; } = string.Empty;
        [Required]
        public int Age { get; set; }
        [Required]
        public string SecurityQuesion { get; set; } = string.Empty;
        [Required]
        public string SecurityAnswer { get; set; } = string.Empty;
    }
}
