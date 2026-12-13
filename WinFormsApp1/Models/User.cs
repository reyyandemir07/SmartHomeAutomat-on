namespace WinFormsApp1.Models
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;

        /// <summary>PBKDF2 ile üretilmiş hash; düz şifre asla saklanmaz.</summary>
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.User;

        public bool IsAdmin => Role == UserRole.Admin;
    }
}
