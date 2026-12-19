using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    /// <summary>Senaryo adımı için arayüzden gelen girdi.</summary>
    public record SceneStep(int DeviceId, bool TurnOn, int? Value);

    /// <summary>Senaryo çalıştırmanın sonucu: uygulanan ve hata veren adımlar.</summary>
    public record SceneRunResult(string SceneName, IReadOnlyList<string> Applied, IReadOnlyList<string> Failed);

    public class SceneService : ServiceBase
    {
        public SceneService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        /// <summary>Senaryoları adımları ve adımların cihazlarıyla birlikte döndürür.</summary>
        public List<Scene> GetAll() => Execute(db =>
            db.Scenes.AsNoTracking()
                .Include(s => s.Actions).ThenInclude(a => a.Device).ThenInclude(d => d!.Room)
                .OrderBy(s => s.Name)
                .ToList());

        public Scene Add(string name, string description, IReadOnlyCollection<SceneStep> steps)
        {
            RequireAdmin();
            var scene = new Scene { Name = name, Description = description };

            return Execute(db =>
            {
                EnsureUniqueName(db, scene.Name, excludeId: 0);
                foreach (SceneAction action in BuildActions(db, steps))
                    scene.Actions.Add(action);
                db.Scenes.Add(scene);
                Log(db, ActivityCategory.Management, $"Senaryo eklendi: {scene.Name} ({scene.Actions.Count} adım)");
                db.SaveChanges();
                return scene;
            });
        }

        public void Update(int sceneId, string name, string description, IReadOnlyCollection<SceneStep> steps)
        {
            RequireAdmin();
            Execute(db =>
            {
                Scene scene = db.Scenes.Include(s => s.Actions).FirstOrDefault(s => s.Id == sceneId)
                              ?? throw new ValidationException("Senaryo bulunamadı.");
                scene.Name = name;
                scene.Description = description;
                EnsureUniqueName(db, scene.Name, excludeId: sceneId);

                // Adımlar küçük bir liste; hepsini silip yeniden eklemek en anlaşılır yol.
                db.SceneActions.RemoveRange(scene.Actions);
                scene.Actions.Clear();
                foreach (SceneAction action in BuildActions(db, steps))
                    scene.Actions.Add(action);

                Log(db, ActivityCategory.Management, $"Senaryo güncellendi: {scene.Name} ({scene.Actions.Count} adım)");
                db.SaveChanges();
            });
        }

        public void Delete(int sceneId)
        {
            RequireAdmin();
            Execute(db =>
            {
                Scene scene = db.Scenes.Find(sceneId) ?? throw new ValidationException("Senaryo bulunamadı.");
                db.Scenes.Remove(scene);
                Log(db, ActivityCategory.Management, $"Senaryo silindi: {scene.Name}");
                db.SaveChanges();
            });
        }

        /// <summary>
        /// Senaryodaki tüm adımları uygular (her kullanıcı çalıştırabilir). Bir adım hata verirse
        /// (ör. değer aralık dışı) diğerleri yine uygulanır ve hata sonuçta raporlanır.
        /// </summary>
        public SceneRunResult Run(int sceneId)
        {
            if (Session.CurrentUser is null)
                throw new UnauthorizedAccessException("Oturum açılmamış.");

            return Execute(db =>
            {
                Scene scene = db.Scenes
                                  .Include(s => s.Actions).ThenInclude(a => a.Device)
                                  .FirstOrDefault(s => s.Id == sceneId)
                              ?? throw new ValidationException("Senaryo bulunamadı.");

                var applied = new List<string>();
                var failed = new List<string>();
                foreach (SceneAction action in scene.Actions.Where(a => a.Device is not null))
                {
                    Device device = action.Device!;
                    try
                    {
                        action.ApplyTo(device);
                        applied.Add($"{device.DeviceName}: {device.StatusText}");
                    }
                    catch (ValidationException ex)
                    {
                        failed.Add($"{device.DeviceName}: {ex.Message}");
                    }
                }

                string summary = $"\"{scene.Name}\" çalıştırıldı: {applied.Count} cihaz ayarlandı";
                if (failed.Count > 0)
                    summary += $", {failed.Count} adım uygulanamadı";
                Log(db, ActivityCategory.Scene, summary);
                db.SaveChanges();
                return new SceneRunResult(scene.Name, applied, failed);
            });
        }

        /// <summary>Adımları doğrular: cihaz var mı, aynı cihaz iki kez mi, değer aralıkta mı.</summary>
        private static List<SceneAction> BuildActions(SmartHomeDbContext db, IReadOnlyCollection<SceneStep> steps)
        {
            if (steps.Count == 0)
                throw new ValidationException("Senaryoda en az bir cihaz adımı olmalıdır.");
            if (steps.GroupBy(s => s.DeviceId).Any(g => g.Count() > 1))
                throw new ValidationException("Bir cihaz senaryoda yalnızca bir kez yer alabilir.");

            var ids = steps.Select(s => s.DeviceId).ToList();
            Dictionary<int, Device> devices = db.Devices.AsNoTracking()
                .Where(d => ids.Contains(d.Id))
                .ToDictionary(d => d.Id);

            var actions = new List<SceneAction>();
            foreach (SceneStep step in steps)
            {
                if (!devices.TryGetValue(step.DeviceId, out Device? device))
                    throw new ValidationException("Senaryodaki cihazlardan biri bulunamadı.");

                int? value = null;
                if (step.TurnOn && step.Value.HasValue && device is IAdjustable adjustable)
                {
                    if (step.Value < adjustable.MinValue || step.Value > adjustable.MaxValue)
                        throw new ValidationException(
                            $"{device.DeviceName} için değer {adjustable.MinValue}-{adjustable.MaxValue} {adjustable.Unit} aralığında olmalıdır.");
                    value = step.Value;
                }

                actions.Add(new SceneAction { DeviceId = step.DeviceId, TurnOn = step.TurnOn, Value = value });
            }
            return actions;
        }

        private static void EnsureUniqueName(SmartHomeDbContext db, string name, int excludeId)
        {
            string lower = name.ToLower();
            if (db.Scenes.Any(s => s.Id != excludeId && s.Name.ToLower() == lower))
                throw new ValidationException($"\"{name}\" adında bir senaryo zaten var.");
        }
    }
}
