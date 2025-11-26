using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Products.Commands.Models
{
    public record UpdateProductCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public string Name { get; init; } = null!;
        public string ShortDescription { get; init; } = null!;
        public string Description { get; init; } = null!;
        public decimal PurchasePrice { get; init; }
        public decimal SellingPrice { get; init; }
        public int InStock { get; init; }
        public int SoldQuantity { get; init; }
        public string CategoryId { get; init; } = null!;
        public string SupplierId { get; init; } = null!;
    }
}
