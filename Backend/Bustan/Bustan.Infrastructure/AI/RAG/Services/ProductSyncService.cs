using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;


namespace Bustan.Infrastructure.AI.RAG.Services
{
    public class ProductSyncService : IProductSyncService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IRagService _chroma;

        public ProductSyncService(
            IUnitOfWorkRepository unit, IRagService chroma)
        {
            _unit = unit;
            _chroma = chroma;
        }

        public async Task SyncChangedProductsAsync(DateTime since)
        {
            var prods = await _unit.ProductRepository
                .FindAllAsync(p => p.UpdatedAt >= since);

            foreach (var p in prods)
            {
                var dto = new ProductRagDto
                {
                    Id = p.Id.ToString(),
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.SellingPrice,
                    InStock = p.InStock
                };
                await _chroma.UpsertProductAsync(dto);
            }
        }

        public async Task UpsertProductAsync(string productId)
        {
            var p = await _unit.ProductRepository
                .FindAsync(p => p.Id == productId);

            if (p != null)
            {
                var dto = new ProductRagDto
                {
                    Id = p.Id.ToString(),
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.SellingPrice,
                    InStock = p.InStock
                };
                await _chroma.UpsertProductAsync(dto);
            }
        }
    }
}
