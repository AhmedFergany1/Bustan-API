

namespace Bustan.Application.AI.RAG.IServices
{
    public interface IProductSyncService
    {
        Task SyncChangedProductsAsync(DateTime since);
        Task UpsertProductAsync(string productId);
    }
}
