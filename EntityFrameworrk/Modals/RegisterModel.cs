using System.ComponentModel.DataAnnotations;

namespace EntityFrameworrk.Modals
{
    public class RegisterModel
    {
        public string? UserName { get; set; }

        [Key]
        public string Emailid { get; set; } = string.Empty;

        public int PhoneNumber { get; set; }

        public string Password { get; set; } = string.Empty;

        public string SecurityQuestion { get; set; } = string.Empty;

        public string SecurityAnswer { get; set; } = string.Empty;
    }
}
