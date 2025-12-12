using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.Interfaces.IRepositories;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bustan.Infrastructure.Background
{
    public class ChromaSyncJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ChromaSyncJob> _logger;

        public ChromaSyncJob(IServiceScopeFactory scopeFactory,
                             ILogger<ChromaSyncJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation("ChromaSyncJob started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var productRepo = scope.ServiceProvider
                        .GetRequiredService<IUnitOfWorkRepository>();

                    var chroma = scope.ServiceProvider
                        .GetRequiredService<IRagService>();

                    var products = await productRepo.ProductRepository.GetAllAsync();
                    _logger.LogInformation("Starting Chroma sync for {Count} products.", products.ToList().Count);

                    foreach (var p in products)
                    {
                        try
                        {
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

                            _logger.LogInformation("Product {Id} synced successfully.", p.Id);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "Failed to sync product {Id} to Chroma.",
                                p.Id);
                        }
                    }

                    _logger.LogInformation("ChromaSyncJob cycle completed. Next run in 24 hours.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Unexpected error occurred inside ChromaSyncJob loop.");
                }

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }

            _logger.LogInformation("ChromaSyncJob stopping.");
        }
    }

}
