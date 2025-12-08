using Bustan.Application.Features.Products.Helpers;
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

        public async Task<ActiveOfferDictionaries> GetDictionariesActiveOffersAsync()
        {
            var now = DateTime.UtcNow;

            var activeOffers = await FindAllAsQuarable(o =>
                        o.IsDeleted == false &&
                        o.StartDate <= now &&
                        o.EndDate >= now,
                    ["OfferProducts"])
                .Select(o => new
                {
                    o.Id,
                    o.Discount,
                    o.Type,
                    o.CategoryId,
                    ProductIds = o.OfferProducts
                        .Select(op => op.ProductId)
                        .ToList()
                })
                .ToListAsync();

            var productOffers = activeOffers
                .Where(o => o.Type == OfferType.OnlyProduct)
                .SelectMany(o => o.ProductIds.Select(pid => new
                {
                    ProductId = pid,
                    o.Discount
                }))
                .GroupBy(x => x.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Max(x => x.Discount));

            var categoryOffers = activeOffers
                .Where(o => o.Type == OfferType.Category && o.CategoryId != null)
                .GroupBy(o => o.CategoryId!)
                .ToDictionary(
                    g => g.Key,
                    g => g.Max(x => x.Discount));

            var generalOfferDiscount = activeOffers
                .Where(o => o.Type == OfferType.General)
                .Max(o => (int?)o.Discount);

            return new ActiveOfferDictionaries(
                productOffers,
                categoryOffers,
                generalOfferDiscount
            );
        }

        public async Task<Offer?> GetActiveOfferByCategoryAsync(string catId)
        {
            var now = DateTime.UtcNow;

            return await FindAllAsQuarable(o =>
                    o.Type == OfferType.Category &&
                    o.CategoryId == catId &&
                    o.IsDeleted == false &&
                    o.StartDate <= now && 
                    o.EndDate >= now)
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
        public async Task<Offer?> GetGeneralActiveOfferAsync()
        {
            var now = DateTime.UtcNow;
            return await FindAllAsQuarable(
                    o => o.Type == OfferType.General &&
                    o.StartDate <= now &&
                    o.IsDeleted == false &&
                    o.EndDate >= now)
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
        public async Task<Offer?> GetActiveOfferByProductAsync(string id)
        {
            var now = DateTime.UtcNow;
            return await FindAllAsQuarable(
                    o => o.Type == OfferType.OnlyProduct &&  
                    o.IsDeleted == false &&
                    o.OfferProducts.Any(op => op.ProductId == id) &&
                    o.StartDate <= now &&
                    o.EndDate >= now, ["OfferProducts"])
                .OrderByDescending(o => o.Discount)
                .FirstOrDefaultAsync();
        }
    }
}
