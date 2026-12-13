namespace WinFormsApp1.Models
{
    /// <summary>Kullanıcıya gösterilebilecek, girdi doğrulama hatası.</summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
