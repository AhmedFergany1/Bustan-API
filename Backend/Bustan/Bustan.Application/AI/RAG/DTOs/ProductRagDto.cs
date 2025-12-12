

namespace Bustan.Application.AI.RAG.DTOs
{
    public class ProductRagDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        //public string ShortDescription { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int InStock { get; set; }
    }
}
