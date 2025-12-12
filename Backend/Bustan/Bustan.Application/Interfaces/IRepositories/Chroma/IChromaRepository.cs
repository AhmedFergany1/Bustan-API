using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IRepositories.Chroma
{
    public interface IChromaRepository
    {
        Task EnsureCollectionExistsAsync(string name);
        Task AddOrUpdateProductAsync(Product product);
        Task<List<string>> SearchAsync(string query, int limit = 5);
    }
}
