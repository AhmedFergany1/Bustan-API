using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;


namespace Bustan.Application.Interfaces.IRepositories.Generic
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(string id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> FindAsync(Expression<Func<T, bool>> criteria, string[]? includes = null);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[]? includes = null);
        IQueryable<T> FindAllAsQuarable(Expression<Func<T, bool>>? criteria = null, string[]? includes = null);
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task<int> CountAsync(Expression<Func<T, bool>>? criteria = null);
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);
        void Delete(T entity);
        void DeleteRangeAsync(IEnumerable<T> entities);
        void Attach(T entity);
        void AttachRange(IEnumerable<T> entities);
        Task<bool> IsExistByIdAsync(string id);
        Task<bool> IsExistAsync(Expression<Func<T, bool>> value);
    }
}
