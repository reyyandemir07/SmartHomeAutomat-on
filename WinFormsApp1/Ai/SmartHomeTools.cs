using System.Text.Json;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>Evdeki tüm cihazları durumlarıyla birlikte listeler.</summary>
    public class ListDevicesTool : AssistantTool
    {
        private readonly DeviceService _devices;

        public ListDevicesTool(DeviceService devices) => _devices = devices;

        public override string Name => "list_devices";

        public override string Description =>
            "Evdeki tüm cihazları listeler: id, ad, tür, oda, açık/kapalı durumu, ayarlanabilir değer " +
            "(birim ve izin verilen aralıkla) ve anlık tahmini tüketim (watt). Bir cihazı değiştirmeden önce " +
            "doğru id'yi bulmak için bunu çağır.";

        public override ToolOutcome Execute(IReadOnlyDictionary<string, JsonElement> input)
        {
            var list = _devices.GetAll().Select(d =>
            {
                var adjustable = d as IAdjustable;
                return new
                {
                    id = d.Id,
                    name = d.DeviceName,
                    type = d.Type.DisplayName(),
                    room = d.Room?.RoomName,
                    is_on = d.IsActive,
                    status = d.StatusText,
                    value = adjustable?.Value,
                    unit = adjustable?.Unit,
                    min = adjustable?.MinValue,
                    max = adjustable?.MaxValue,
                    power_watts = Math.Round(d.EstimatedPowerWatts, 1)
                };
            });
            return new ToolOutcome(ToJson(list));
        }
    }

    /// <summary>Bir cihazı açar veya kapatır. Kapı kilidi asistan tarafından açılamaz.</summary>
    public class SetDevicePowerTool : AssistantTool
    {
        private readonly DeviceService _devices;

        public SetDevicePowerTool(DeviceService devices) => _devices = devices;

        public override string Name => "set_device_power";

        public override string Description =>
            "Bir cihazı açar (on=true) veya kapatır (on=false). Kapı kilidinde on=true kilitler, on=false kilidi açar; " +
            "güvenlik nedeniyle kilidi açma isteği reddedilir.";

        public override IReadOnlyDictionary<string, object> Parameters => new Dictionary<string, object>
        {
            ["device_id"] = new { type = "integer", description = "list_devices'tan alınan cihaz id'si" },
            ["on"] = new { type = "boolean", description = "true: aç / kilitle, false: kapat" }
        };

        public override IReadOnlyList<string> Required => new[] { "device_id", "on" };

        public override ToolOutcome Execute(IReadOnlyDictionary<string, JsonElement> input)
        {
            if (!TryGetInt(input, "device_id", out int id) || !TryGetBool(input, "on", out bool on))
                return ToolOutcome.Error("Geçersiz girdi: device_id (tamsayı) ve on (true/false) gerekli.");

            Device? device = _devices.GetAll().FirstOrDefault(d => d.Id == id);
            if (device is null)
                return ToolOutcome.Error($"{id} numaralı cihaz bulunamadı.");

            // Güvenlik kuralı kodda uygulanır; modelin isteğine bırakılmaz.
            if (device.Type == DeviceType.DoorLock && !on)
                return ToolOutcome.Error("Güvenlik nedeniyle kapı kilidi asistan tarafından açılamaz. " +
                                         "Kullanıcı kilidi ana ekrandan kendisi açmalı.");

            Device updated = _devices.SetPower(id, on);
            return new ToolOutcome($"{updated.DeviceName}: {updated.StatusText}", DataChanged: true);
        }
    }

    /// <summary>Ayarlanabilir bir cihazın değerini (parlaklık, sıcaklık, açıklık) değiştirir.</summary>
    public class SetDeviceValueTool : AssistantTool
    {
        private readonly DeviceService _devices;

        public SetDeviceValueTool(DeviceService devices) => _devices = devices;

        public override string Name => "set_device_value";

        public override string Description =>
            "Ayarlanabilir bir cihazın değerini değiştirir: lamba parlaklığı (%), termostat/klima sıcaklığı (°C) " +
            "veya perde açıklığı (%). Cihaz kapalıysa ayrıca açılır. Değer list_devices'taki min-max aralığında olmalı.";

        public override IReadOnlyDictionary<string, object> Parameters => new Dictionary<string, object>
        {
            ["device_id"] = new { type = "integer", description = "list_devices'tan alınan cihaz id'si" },
            ["value"] = new { type = "integer", description = "Yeni değer (cihazın min-max aralığında)" }
        };

        public override IReadOnlyList<string> Required => new[] { "device_id", "value" };

        public override ToolOutcome Execute(IReadOnlyDictionary<string, JsonElement> input)
        {
            if (!TryGetInt(input, "device_id", out int id) || !TryGetInt(input, "value", out int value))
                return ToolOutcome.Error("Geçersiz girdi: device_id ve value tamsayı olmalı.");

            try
            {
                Device updated = _devices.SetValue(id, value);
                // "Lambayı %50 yap" diyen kullanıcı cihazın açılmasını da bekler.
                if (!updated.IsActive)
                    updated = _devices.SetPower(id, true);
                return new ToolOutcome($"{updated.DeviceName}: {updated.StatusText}", DataChanged: true);
            }
            catch (ValidationException ex)
            {
                // Aralık dışı değer, bulunamayan cihaz vb. modele geri bildirilir; o da kullanıcıya açıklar.
                return ToolOutcome.Error(ex.Message);
            }
        }
    }
}
