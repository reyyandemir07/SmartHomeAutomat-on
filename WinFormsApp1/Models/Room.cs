namespace WinFormsApp1.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;

        public virtual ICollection<Device> Devices { get; set; } = new List<Device>();

        public override string ToString() => string.IsNullOrWhiteSpace(Floor) ? RoomName : $"{RoomName} ({Floor})";
    }
}
