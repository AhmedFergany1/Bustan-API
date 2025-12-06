namespace Bustan.Application.Features.Products.Queries.Results
{
    public abstract class BaseProductListDto
    {
        public string ProductId { get; set; }
        public string Name { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal FinalPrice { get; set; }

        public int InStock { get; set; }
        public int SoldQuantity { get; set; }

        public bool HasActiveOffer { get; set; }
        public int ReviewsCount { get; set; }
        public double AverageRating { get; set; }

        public DateTime CreatedAt { get; set; }

        public string CategoryId { get; set; }
    }
}

