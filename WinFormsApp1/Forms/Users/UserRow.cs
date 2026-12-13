using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Users
{
    /// <summary>Kullanıcı tablosundaki bir satır (şifre hash'i tabloya taşınmaz).</summary>
    public class UserRow
    {
        public int Id { get; init; }
        public string Username { get; init; } = string.Empty;
        public UserRole Role { get; init; }
        public string RoleName => RoleDisplayName(Role);
        public bool IsCurrentUser => Session.CurrentUser?.Id == Id;

        public static UserRow FromUser(User user) => new() { Id = user.Id, Username = user.Username, Role = user.Role };

        public static string RoleDisplayName(UserRole role) => role == UserRole.Admin ? "Yönetici" : "Kullanıcı";
    }
}
