using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    /// <summary>Günlük ekranı için filtre ölçütleri.</summary>
    public record ActivityFilter(DateTime From, DateTime To, ActivityCategory? Category = null, string? Search = null);

    public class ActivityLogService : ServiceBase
    {
        public const int MaxRows = 5000;

        public ActivityLogService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        /// <summary>Servis katmanı dışındaki olayları (ör. asistan komutları) günlüğe yazar.</summary>
        public void Write(ActivityCategory category, string message) => Execute(db =>
        {
            Log(db, category, message);
            db.SaveChanges();
        });

        /// <summary>Filtreye uyan kayıtları en yeniden eskiye döndürür (en fazla <see cref="MaxRows"/>).</summary>
        public List<ActivityLog> Get(ActivityFilter filter)
        {
            if (filter.From > filter.To)
                throw new ValidationException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

            DateTime from = filter.From.Date;
            DateTime toExclusive = filter.To.Date.AddDays(1);

            return Execute(db =>
            {
                IQueryable<ActivityLog> query = db.ActivityLogs.AsNoTracking()
                    .Where(l => l.Timestamp >= from && l.Timestamp < toExclusive);

                if (filter.Category is { } category)
                    query = query.Where(l => l.Category == category);

                IEnumerable<ActivityLog> rows = query.OrderByDescending(l => l.Timestamp).AsEnumerable();

                // Metin araması bellekte yapılır: SQLite'ın lower() fonksiyonu Türkçe harfleri (Ş, İ, Ç...) tanımaz.
                if (!string.IsNullOrWhiteSpace(filter.Search))
                {
                    string text = filter.Search.Trim();
                    rows = rows.Where(l => l.Message.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                                           || l.Username.Contains(text, StringComparison.CurrentCultureIgnoreCase));
                }

                return rows.Take(MaxRows).ToList();
            });
        }

        /// <summary>Belirtilen tarihten eski kayıtları siler (yalnızca yönetici); silinen kayıt sayısını döndürür.</summary>
        public int DeleteOlderThan(DateTime date)
        {
            RequireAdmin();
            return Execute(db =>
            {
                DateTime limit = date.Date;
                int count = db.ActivityLogs.Where(l => l.Timestamp < limit).ExecuteDelete();
                Log(db, ActivityCategory.Management, $"{limit:dd.MM.yyyy} öncesine ait {count} günlük kaydı silindi");
                db.SaveChanges();
                return count;
            });
        }
    }
}
