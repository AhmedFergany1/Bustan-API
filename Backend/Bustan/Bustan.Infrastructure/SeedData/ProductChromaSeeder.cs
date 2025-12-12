using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bustan.Infrastructure.SeedData
{
    public class ProductChromaSeeder : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProductChromaSeeder> _logger;
        private bool _hasRun = false;

        public ProductChromaSeeder(
            IServiceScopeFactory scopeFactory,
            ILogger<ProductChromaSeeder> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (_hasRun)
            {
                _logger.LogInformation("ProductChromaSeeder already ran. Skipping.");
                return;
            }

            _logger.LogInformation("ProductChromaSeeder started.");

            try
            {
                using var scope = _scopeFactory.CreateScope();

                var repo = scope.ServiceProvider
                    .GetRequiredService<IUnitOfWorkRepository>();

                var chroma = scope.ServiceProvider
                    .GetRequiredService<IRagService>();

                var products = await repo.ProductRepository.GetAllAsync();

                _logger.LogInformation("Found {Count} products to seed into Chroma.", products.ToList().Count);

                foreach (var p in products)
                {
                    try
                    {
                        _logger.LogInformation("Upserting product {ProductId} - {Name}", p.Id, p.Name);

                        await chroma.UpsertProductAsync(
                                new ProductRagDto()
                                {
                                    Id = p.Id,
                                    Name = p.Name,
                                    Price = p.SellingPrice,
                                    Description = p.Description,
                                    //ShortDescription = p.ShortDescription,
                                    InStock = p.InStock,
                                }
                            );

                        _logger.LogInformation("Successfully upserted product {ProductId}.", p.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Error while upserting product {ProductId} - {Name}",
                            p.Id, p.Name);
                    }
                }

                _logger.LogInformation("ProductChromaSeeder completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "ProductChromaSeeder failed unexpectedly!");
            }

            _hasRun = true;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("ProductChromaSeeder stopping.");
            return Task.CompletedTask;
        }
    }

}
