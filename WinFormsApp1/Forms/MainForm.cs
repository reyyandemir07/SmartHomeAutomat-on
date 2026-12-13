using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    /// <summary>
    /// Ana pencere. Şimdilik odaları ve cihazları salt-okunur listeler;
    /// DevExpress arayüzü ve cihaz kontrolleri Aşama 4'te eklenecek.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly RoomService _rooms;
        private readonly DeviceService _devices;

        /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
        public bool LoggedOut { get; private set; }

        public MainForm(RoomService rooms, DeviceService devices)
        {
            _rooms = rooms;
            _devices = devices;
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
            try
            {
                lstRooms.DataSource = _rooms.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Odalar yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstRooms_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lvDevices.Items.Clear();
            if (lstRooms.SelectedItem is not Room room)
                return;

            foreach (Device d in _devices.GetByRoom(room.Id))
            {
                var item = new ListViewItem(d.DeviceName);
                item.SubItems.Add(d.Type.DisplayName());
                item.SubItems.Add(d.StatusText);                       // çok biçimli: her tür kendi metnini verir
                item.SubItems.Add($"{d.EstimatedPowerWatts:0.#} W");  // çok biçimli: her tür kendi tüketimini hesaplar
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
