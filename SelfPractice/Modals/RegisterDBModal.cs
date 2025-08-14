using System.ComponentModel.DataAnnotations;

namespace SelfPractice.Modals
{
    public class RegisterDBModal
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        [Key]
        public string Email { get; set; }= string.Empty;
        public int Age { get; set; }
        public string SecurityQuesion { get; set; } = string.Empty;
        public string SecurityAnswer { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;



    }
}
