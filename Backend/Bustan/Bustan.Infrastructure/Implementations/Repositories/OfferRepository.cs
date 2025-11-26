using Bustan.Application.Interfaces.IRepositories;
using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Implementations.Repositories
{
    public class OfferRepository : GenericRepository<Offer> , IOfferRepository
    {
        private readonly BustanDbContext _context;
        public OfferRepository(BustanDbContext context): base(context)
        {
            _context = context;
        }

        public async Task<Offer?> GetActiveOfferByCategoryAsync(string catId)
        {
            return await FindAllAsQuarable(o =>
                    o.Type == OfferType.Category &&
                    o.CategoryId == catId &&
                    o.IsActive)
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
        public async Task<Offer?> GetGeneralActiveOfferAsync()
        {
            return await FindAllAsQuarable(
                    o => o.Type == OfferType.General &&
                    o.IsActive)
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
        public async Task<Offer?> GetActiveOfferByProductAsync(string id)
        {
            return await FindAllAsQuarable(
                    o => o.Type == OfferType.OnlyProduct &&                 
                    o.OfferProducts.Any(op => op.ProductId == id) &&
                    o.IsActive, ["OfferProducts"])
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
    }
}
