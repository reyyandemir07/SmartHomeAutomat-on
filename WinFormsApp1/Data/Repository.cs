using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    /// <summary>EF Core ile çalışan genel (generic) repository.</summary>
    public class Repository<T> : IRepository<T> where T : EntityBase
    {
        protected readonly SmartHomeDbContext Context;
        protected readonly DbSet<T> Set;

        public Repository(SmartHomeDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public virtual List<T> GetAll() => Set.ToList();

        public virtual List<T> Find(Expression<Func<T, bool>> predicate) => Set.Where(predicate).ToList();

        public virtual T? GetById(int id) => Set.Find(id);

        public bool Any(Expression<Func<T, bool>> predicate) => Set.Any(predicate);

        public void Add(T entity) => Set.Add(entity);

        public void Update(T entity) => Set.Update(entity);

        public void Delete(T entity) => Set.Remove(entity);

        public int SaveChanges() => Context.SaveChanges();
    }
}
