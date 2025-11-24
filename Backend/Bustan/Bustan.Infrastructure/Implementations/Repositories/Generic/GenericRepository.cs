using Bustan.Application.Interfaces.IRepositories.Generic;
using Bustan.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<T> AddAsync(T entity)
        {
            await query.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await query.AddRangeAsync(entities);
            return entities;
        }

        public void Attach(T entity)
        {
            query.Attach(entity);
        }
        public void AttachRange(IEnumerable<T> entities)
        {
            query.AttachRange(entities);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? criteria = null)
        {
            if (criteria == null)
            {
                return await query.CountAsync();
            }
            return await query.Where(criteria).CountAsync();
        }

        public void Delete(T entity)
        {
            query.Remove(entity);
        }

        public void DeleteRangeAsync(IEnumerable<T> entities)
        {
            query.RemoveRange(entities);
        }

        public async Task<IEnumerable<T>> FindAllAsync(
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
        public IQueryable<T> FindAllQuarableAsync(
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
            return q.AsNoTracking().AsQueryable();
        }

        public Task<T?> FindAsync(Expression<Func<T, bool>> criteria, string[]? includes = null)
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

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(string id)
        {
            return await query.FindAsync(id);
        }

        public void Update(T entity)
        {
            query.Update(entity);
        }

        public void UpdateRange(IEnumerable<T> entities)
        {
            query.UpdateRange(entities);
        }

    }
}
