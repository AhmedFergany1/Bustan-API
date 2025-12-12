using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.Queue;
using System.Collections.Concurrent;


namespace Bustan.Infrastructure.AI.RAG.Queue
{
    public class ProductUpsertQueue : IProductUpsertQueue
    {
        private readonly ConcurrentQueue<ProductRagDto> _queue = new();

        public void Enqueue(ProductRagDto product)
        {
            _queue.Enqueue(product);
        }

        public bool TryDequeue(out ProductRagDto product)
        {
            return _queue.TryDequeue(out product);
        }
    }
}
