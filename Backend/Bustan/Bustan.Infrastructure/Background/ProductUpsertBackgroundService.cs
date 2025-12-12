using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.AI.RAG.Queue;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


namespace Bustan.Infrastructure.Background
{
    public class ProductUpsertBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProductUpsertBackgroundService> _logger;

        public ProductUpsertBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<ProductUpsertBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ProductUpsertBackgroundService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var queue = scope.ServiceProvider
                        .GetRequiredService<IProductUpsertQueue>(); // scoped

                    var chroma = scope.ServiceProvider
                        .GetRequiredService<IRagService>(); // scoped
                   
                    while (queue.TryDequeue(out var product))
                    {
                        try
                        {
                            await chroma.UpsertProductAsync(product);
                            _logger.LogInformation("Upserted product {ProductId} to Chroma.", product.Id);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to upsert product {ProductId}", product.Id);
                            // Optionally: re-enqueue for retry
                            //_queue.Enqueue(product);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in background service loop.");
                }

                // Adjustable delay to prevent CPU spinning
                await Task.Delay(500, stoppingToken);
            }

            _logger.LogInformation("ProductUpsertBackgroundService stopping.");
        }
    }
}
