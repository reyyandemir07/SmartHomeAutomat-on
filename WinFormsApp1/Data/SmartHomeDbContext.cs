using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    public class SmartHomeDbContext : DbContext
    {
        public static string DatabasePath => System.IO.Path.Combine(AppContext.BaseDirectory, "smart_home.db");

        public DbSet<User> Users => Set<User>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Scene> Scenes => Set<Scene>();
        public DbSet<SceneAction> SceneActions => Set<SceneAction>();
        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

        public SmartHomeDbContext() { }

        public SmartHomeDbContext(DbContextOptions<SmartHomeDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(u => u.Username).IsUnique();
                e.Property(u => u.Username).HasMaxLength(50);
                e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<Room>(e =>
            {
                e.Property(r => r.RoomName).HasMaxLength(100);
                e.Property(r => r.Floor).HasMaxLength(50);
                e.HasMany(r => r.Devices)
                 .WithOne(d => d.Room)
                 .HasForeignKey(d => d.RoomId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Kalıtım hiyerarşisi tek tabloda (Table-Per-Hierarchy); "DeviceType" sütunu hangi alt sınıf olduğunu söyler.
            modelBuilder.Entity<Device>(e =>
            {
                e.ToTable("Devices");
                e.Property(d => d.DeviceName).HasMaxLength(100);
                e.Property(d => d.IsActive);
                e.HasDiscriminator<string>("DeviceType")
                 .HasValue<Light>(nameof(DeviceType.Light))
                 .HasValue<Thermostat>(nameof(DeviceType.Thermostat))
                 .HasValue<SmartPlug>(nameof(DeviceType.Plug))
                 .HasValue<Curtain>(nameof(DeviceType.Curtain))
                 .HasValue<Camera>(nameof(DeviceType.Camera))
                 .HasValue<DoorLock>(nameof(DeviceType.DoorLock))
                 .HasValue<Television>(nameof(DeviceType.Tv));
                e.Property<string>("DeviceType").HasMaxLength(30);
            });

            modelBuilder.Entity<AdjustableDevice>()
                .Property(d => d.Value)
                .HasColumnName("Value");

            modelBuilder.Entity<Scene>(e =>
            {
                e.HasIndex(s => s.Name).IsUnique();
                e.Property(s => s.Name).HasMaxLength(100);
                e.Property(s => s.Description).HasMaxLength(250);
                e.HasMany(s => s.Actions)
                 .WithOne(a => a.Scene)
                 .HasForeignKey(a => a.SceneId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Cihaz silinince onu kullanan senaryo adımları da silinir.
            modelBuilder.Entity<SceneAction>()
                .HasOne(a => a.Device)
                .WithMany()
                .HasForeignKey(a => a.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityLog>(e =>
            {
                e.HasIndex(l => l.Timestamp);
                e.Property(l => l.Username).HasMaxLength(50);
                e.Property(l => l.Category).HasConversion<string>().HasMaxLength(20);
                e.Property(l => l.Message).HasMaxLength(ActivityLog.MaxMessageLength);
            });
        }
    }
}
