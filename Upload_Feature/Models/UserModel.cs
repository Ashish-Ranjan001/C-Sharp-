namespace Upload_Feature.Models
{
    public class UserModel
    {
        public  int  UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public IFormFile ProfilePictuer { get; set; }   

    }
}
