using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    /// <summary>
    /// Servislerin ortak atası: veritabanı bağlamı üretir, yetki kontrolü yapar ve
    /// veritabanı hatalarını kullanıcıya gösterilebilir mesajlara çevirir.
    /// </summary>
    public abstract class ServiceBase
    {
        private readonly Func<SmartHomeDbContext> _dbFactory;

        protected ServiceBase(Func<SmartHomeDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>Kısa ömürlü bir DbContext açar, işlemi çalıştırır ve hataları anlamlı hâle getirir.</summary>
        protected TResult Execute<TResult>(Func<SmartHomeDbContext, TResult> action)
        {
            try
            {
                using SmartHomeDbContext db = _dbFactory();
                return action(db);
            }
            catch (DbUpdateException ex)
            {
                throw new ValidationException(
                    "Kayıt veritabanına yazılamadı. Aynı bilgilere sahip başka bir kayıt olabilir.\n" +
                    $"Ayrıntı: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        protected void Execute(Action<SmartHomeDbContext> action) =>
            Execute(db => { action(db); return true; });

        /// <summary>
        /// Aynı DbContext'e bir günlük kaydı ekler; asıl değişiklikle birlikte tek
        /// SaveChanges içinde yazılır, böylece kayıt ile işlem birbirinden kopmaz.
        /// </summary>
        protected static void Log(SmartHomeDbContext db, ActivityCategory category, string message, string? username = null)
        {
            db.ActivityLogs.Add(new ActivityLog
            {
                Timestamp = DateTime.Now,
                Username = username ?? Session.CurrentUser?.Username ?? "sistem",
                Category = category,
                Message = message
            });
        }

        protected static void RequireAdmin()
        {
            if (!Session.IsAdmin)
                throw new UnauthorizedAccessException("Bu işlem için yönetici yetkisi gerekir.");
        }
    }
}
