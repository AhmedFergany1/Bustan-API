using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class ProductRepository : GenericRepository<Product> , IProductRepository
    {
        private readonly BustanDbContext _context;
        public ProductRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }

        public override async Task<Product?> GetByIdAsync(string id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Images)
                .Include(p => p.Reviews)
                .Include(p => p.OfferProducts)
                    .ThenInclude(op => op.Offer)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public override IQueryable<Product> FindAllAsQuarable(
            Expression<Func<Product, bool>>? criteria = null, 
            string[]? includes = null)
        {
            IQueryable<Product> query = _context.Products.AsNoTracking();

            if (criteria != null)
            {
                query = query.Where(criteria);
            }

            return query
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Images)
                .Include(p => p.Reviews)
                .Include(p => p.OfferProducts)
                    .ThenInclude(op => op.Offer)
                .AsNoTracking().AsQueryable();
        }

        public async Task<List<Product>> GetByIdsAsync(IEnumerable<string> ids)
        {
            if (ids == null || !ids.Any())
                return new List<Product>();

            return await _context.Products
                .AsNoTracking()
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
        }

    }
}
