using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    public class SmartHomeDbContext : DbContext
    {
        public static string DatabasePath => Path.Combine(AppContext.BaseDirectory, "smart_home.db");

        public DbSet<User> Users => Set<User>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Device> Devices => Set<Device>();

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
                e.Ignore(u => u.IsAdmin);
            });

            modelBuilder.Entity<Room>(e =>
            {
                e.Property(r => r.RoomName).HasMaxLength(100);
                e.Property(r => r.Floor).HasMaxLength(50);
            });

            modelBuilder.Entity<Device>(e =>
            {
                e.Property(d => d.DeviceName).HasMaxLength(100);
                e.Property(d => d.DeviceType).HasConversion<string>().HasMaxLength(30);
            });
        }
    }
}
