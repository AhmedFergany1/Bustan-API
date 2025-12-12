
using Bustan.Application.AI.RAG.DTOs;

namespace Bustan.Application.AI.RAG.Queue
{
    public interface IProductUpsertQueue
    {
        void Enqueue(ProductRagDto product);
        bool TryDequeue(out ProductRagDto product);
    }
}
