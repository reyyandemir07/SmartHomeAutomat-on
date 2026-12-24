namespace WinFormsApp1.Ai
{
    /// <summary>
    /// API anahtarlarını ortam değişkenlerinden okur; anahtar hiçbir zaman koda veya repoya yazılmaz.
    /// Önce sürecin, sonra kullanıcının değişkenine bakılır (Visual Studio anahtar ayarlanmadan
    /// önce açıldıysa değişken süreçte görünmeyebilir).
    /// </summary>
    public static class ApiKeys
    {
        public const string Gemini = "GEMINI_API_KEY";
        public const string Anthropic = "ANTHROPIC_API_KEY";

        public static string? Read(string variable)
        {
            string? key = Environment.GetEnvironmentVariable(variable);
            if (string.IsNullOrWhiteSpace(key))
                key = Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.User);
            return string.IsNullOrWhiteSpace(key) ? null : key.Trim();
        }

        public static bool Exists(string variable) => Read(variable) is not null;
    }
}
