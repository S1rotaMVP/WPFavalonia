namespace SafeNotes.Models
{
    public class User
    {
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
    }
}