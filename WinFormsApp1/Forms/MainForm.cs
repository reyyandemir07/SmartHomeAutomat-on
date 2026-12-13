using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    /// <summary>
    /// Ana pencere. Şimdilik odaları ve cihazları salt-okunur listeler;
    /// cihaz kontrol kartları Aşama 3'te eklenecek.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Func<SmartHomeDbContext> _dbFactory;

        /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
        public bool LoggedOut { get; private set; }

        public MainForm(Func<SmartHomeDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            User? user = Session.CurrentUser;
            lblWelcome.Text = user is null
                ? "Hoş geldiniz"
                : $"Hoş geldiniz, {user.Username} ({(user.IsAdmin ? "Yönetici" : "Kullanıcı")})";

            LoadRooms();
        }

        private void LoadRooms()
        {
            using var db = _dbFactory();
            List<Room> rooms = db.Rooms.AsNoTracking().OrderBy(r => r.Floor).ThenBy(r => r.RoomName).ToList();
            lstRooms.DataSource = rooms;
        }

        private void lstRooms_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lvDevices.Items.Clear();
            if (lstRooms.SelectedItem is not Room room)
                return;

            using var db = _dbFactory();
            List<Device> devices = db.Devices.AsNoTracking()
                .Where(d => d.RoomId == room.Id)
                .OrderBy(d => d.DeviceName)
                .ToList();

            foreach (Device d in devices)
            {
                var range = d.DeviceType.ValueRange();
                string value = range is null ? "-" : $"{d.Value} {range.Value.Unit}";
                var item = new ListViewItem(d.DeviceName);
                item.SubItems.Add(d.DeviceType.DisplayName());
                item.SubItems.Add(d.IsActive ? "Açık" : "Kapalı");
                item.SubItems.Add(value);
                lvDevices.Items.Add(item);
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }
    }
}
