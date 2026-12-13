namespace WinFormsApp1.Models
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class User : EntityBase
    {
        private string _username = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                string name = value?.Trim() ?? string.Empty;
                if (name.Length < 3)
                    throw new ValidationException("Kullanıcı adı en az 3 karakter olmalıdır.");
                if (name.Length > 50)
                    throw new ValidationException("Kullanıcı adı en fazla 50 karakter olabilir.");
                if (!name.All(c => char.IsLetterOrDigit(c) || c is '_' or '.'))
                    throw new ValidationException("Kullanıcı adı yalnızca harf, rakam, '_' ve '.' içerebilir.");
                _username = name;
            }
        }

        /// <summary>PBKDF2 ile üretilmiş hash; düz şifre asla saklanmaz.</summary>
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.User;

        public bool IsAdmin => Role == UserRole.Admin;

        public override string ToString() => Username;
    }
}
