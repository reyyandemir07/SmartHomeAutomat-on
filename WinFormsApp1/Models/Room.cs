namespace WinFormsApp1.Models
{
    public class Room : EntityBase
    {
        private string _roomName = string.Empty;
        private string _floor = string.Empty;

        public string RoomName
        {
            get => _roomName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ValidationException("Oda adı boş olamaz.");
                if (value.Trim().Length > 100)
                    throw new ValidationException("Oda adı en fazla 100 karakter olabilir.");
                _roomName = value.Trim();
            }
        }

        public string Floor
        {
            get => _floor;
            set
            {
                string floor = value?.Trim() ?? string.Empty;
                if (floor.Length > 50)
                    throw new ValidationException("Kat bilgisi en fazla 50 karakter olabilir.");
                _floor = floor;
            }
        }

        public virtual ICollection<Device> Devices { get; set; } = new List<Device>();

        public override string ToString() => string.IsNullOrWhiteSpace(Floor) ? RoomName : $"{RoomName} ({Floor})";
    }
}
