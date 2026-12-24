using System.Text.Json;

namespace WinFormsApp1.Ai
{
    /// <summary>Bir aracın çalıştırılma sonucu: modele dönecek metin, hata mı, veri değişti mi.</summary>
    public record ToolOutcome(string Content, bool IsError = false, bool DataChanged = false)
    {
        public static ToolOutcome Error(string message) => new(message, IsError: true);
    }

    /// <summary>
    /// Yapay zekâ asistanının çağırabileceği bir araç (tool). Her araç adını, açıklamasını,
    /// girdi şemasını tanımlar ve <see cref="Execute"/> ile kendi işini yapar.
    /// Yeni bir komut eklemek için bu sınıftan türetmek yeterlidir.
    /// </summary>
    public abstract class AssistantTool
    {
        public abstract string Name { get; }
        public abstract string Description { get; }

        /// <summary>JSON şemasındaki "properties" alanı (parametre adı → şema).</summary>
        public virtual IReadOnlyDictionary<string, object> Parameters => new Dictionary<string, object>();

        /// <summary>Zorunlu parametre adları.</summary>
        public virtual IReadOnlyList<string> Required => Array.Empty<string>();

        /// <summary>Aracı çalıştırır. Model hatalı girdi gönderirse hata sonucu döner, istisna fırlatmaz.</summary>
        public abstract ToolOutcome Execute(IReadOnlyDictionary<string, JsonElement> input);

        // Model girdisi doğrulanmadan çalıştırılmaz: tür ve varlık burada kontrol edilir.
        protected static bool TryGetInt(IReadOnlyDictionary<string, JsonElement> input, string key, out int value)
        {
            value = 0;
            if (!input.TryGetValue(key, out JsonElement e) || e.ValueKind != JsonValueKind.Number)
                return false;
            if (e.TryGetInt32(out value))
                return true;

            // Bazı modeller tam sayıyı 40.0 biçiminde gönderir; kesirli değer ise kabul edilmez.
            if (!e.TryGetDouble(out double number) || number != Math.Truncate(number) || Math.Abs(number) > int.MaxValue)
                return false;
            value = (int)number;
            return true;
        }

        protected static bool TryGetBool(IReadOnlyDictionary<string, JsonElement> input, string key, out bool value)
        {
            value = false;
            if (!input.TryGetValue(key, out JsonElement e))
                return false;
            if (e.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                return false;
            value = e.GetBoolean();
            return true;
        }

        protected static string ToJson(object value) =>
            JsonSerializer.Serialize(value, new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
    }
}
