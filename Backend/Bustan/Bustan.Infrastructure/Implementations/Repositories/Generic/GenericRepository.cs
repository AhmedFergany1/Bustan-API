using Bustan.Application.Interfaces.IRepositories.Generic;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Bustan.Infrastructure.Implementations.Repositories.Generic
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly BustanDbContext _context;
        private readonly DbSet<T> query;

        public GenericRepository(BustanDbContext context)
        {
            _context = context;
            query = _context.Set<T>();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await query.AddAsync(entity);
            return entity;
        }

        public virtual async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await query.AddRangeAsync(entities);
            return entities;
        }

        public virtual void Attach(T entity)
        {
            query.Attach(entity);
        }
        public virtual void AttachRange(IEnumerable<T> entities)
        {
            query.AttachRange(entities);
        }

        public virtual async Task<int> CountAsync(
            Expression<Func<T, bool>>? criteria = null)
        {
            if (criteria == null)
            {
                return await query.CountAsync();
            }
            return await query.Where(criteria).CountAsync();
        }

        public virtual void Delete(T entity)
        {
            query.Remove(entity);
        }

        public virtual void DeleteRangeAsync(IEnumerable<T> entities)
        {
            query.RemoveRange(entities);
        }

        public virtual async Task<IEnumerable<T>> FindAllAsync(
            Expression<Func<T, bool>> criteria, string[]? includes = null)
        {
            IQueryable<T> q = query.Where(criteria);

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    q = q.Include(include);
                }
            }
            return await q.AsNoTracking().ToListAsync();
        }
        public virtual IQueryable<T> FindAllAsQuarable(
            Expression<Func<T, bool>>? criteria = null, string[]? includes = null)
        {
            IQueryable<T> q = query;

            if(criteria != null)
            {
                q = q.Where(criteria);
            }

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    q = q.Include(include);
                }
            }
            return q.AsNoTracking().AsQueryable();
        }

        public virtual Task<T?> FindAsync(Expression<Func<T, bool>> criteria, string[]? includes = null)
        {
            IQueryable<T> q = query;

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    q = q.Include(include);
                }
            }
            return q.FirstOrDefaultAsync(criteria);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await query.AsNoTracking().ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(string id)
        {
            return await query.FindAsync(id);
        }

        public virtual void Update(T entity)
        {
            query.Update(entity);
        }

        public virtual void UpdateRange(IEnumerable<T> entities)
        {
            query.UpdateRange(entities);
        }

        public async Task<bool> IsExistByIdAsync(string id)
        {
            //return await query.SingleOrDefaultAsync(e => EF.Property<string>(e, "Id") == id) != null;
            return await query.FindAsync(id) != null;
        }
        public async Task<bool> IsExistAsync(Expression<Func<T, bool>> value)
        {
            return await query.AnyAsync(value);
        }

    }
}
