using System.Linq.Expressions;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    /// <summary>Her varlık için ortak CRUD işlemleri.</summary>
    public interface IRepository<T> where T : EntityBase
    {
        List<T> GetAll();
        List<T> Find(Expression<Func<T, bool>> predicate);
        T? GetById(int id);
        bool Any(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        int SaveChanges();
    }
}
