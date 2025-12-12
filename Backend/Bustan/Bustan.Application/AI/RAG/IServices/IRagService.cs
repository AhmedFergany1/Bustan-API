using Bustan.Application.AI.RAG.DTOs;

namespace Bustan.Application.AI.RAG.IServices
{
    public interface IRagService
    {
        Task IndexDocumentAsync(Stream stream, string fileName, string collectionName);
        Task<string> AskWithRAGAsync(string question, string collectionName);

        Task UpsertProductAsync(ProductRagDto product);
        //Task DeleteProductAsync(string productId);
        Task<List<ProductRagDto>> SemanticSearchAsync(string query, int topK = 5);
    }
}



