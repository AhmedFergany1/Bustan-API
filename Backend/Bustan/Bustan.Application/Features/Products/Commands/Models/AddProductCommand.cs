using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Products.Commands.Models
{
    public record AddProductCommand : IRequest<Response<string>>
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();
        public string Name { get; init; } = null!;
        public string ShortDescription { get; init; } = null!;
        public string Description { get; init; } = null!;
        public decimal PurchasePrice { get; init; }
        public decimal SellingPrice { get; init; }
        public int InStock { get; init; }
        public int SoldQuantity { get; init; } = 0;
        public string CategoryId { get; init; } = null!;
        public string SupplierId { get; init; } = null!;
    }
}
