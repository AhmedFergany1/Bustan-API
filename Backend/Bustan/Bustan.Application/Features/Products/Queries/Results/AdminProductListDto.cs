namespace Bustan.Application.Features.Products.Queries.Results
{
    public class AdminProductListDto : BaseProductListDto
    {
        public int InStock { get; set; }
        public int SoldQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

