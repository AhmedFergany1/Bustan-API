using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class WishlistProductRepository : GenericRepository<WishlistProduct> , IWishlistProductRepository
    {
        private readonly BustanDbContext _context;
        public WishlistProductRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }

        public override IQueryable<WishlistProduct> FindAllAsQuarable(
            Expression<Func<WishlistProduct, bool>>? criteria = null, string[]? includes = null)
        {
            IQueryable<WishlistProduct> query = _context.WishlistProducts.AsNoTracking();

            if (criteria != null)
            {
                query = query.Where(criteria);
            }

            return query
                .Include(wp => wp.Product)
                    .ThenInclude(p => p.Category)
                .Include(wp => wp.Product)
                    .ThenInclude(p => p.Images)
                .Include(wp => wp.Product)
                    .ThenInclude(p => p.Reviews)
                .Include(wp => wp.Product)
                    .ThenInclude(p => p.OfferProducts)
                        .ThenInclude(op => op.Offer)
                .AsNoTracking().AsQueryable();
        }
    }
}