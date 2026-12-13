namespace WinFormsApp1.Models
{
    /// <summary>Ayarlanabilir sayısal değeri olan cihazlar (parlaklık, sıcaklık, açıklık).</summary>
    public interface IAdjustable
    {
        int Value { get; }
        int MinValue { get; }
        int MaxValue { get; }
        string Unit { get; }

        /// <summary>Değeri ayarlar; aralık dışındaysa <see cref="ValidationException"/> fırlatır.</summary>
        void SetValue(int value);
    }
}
