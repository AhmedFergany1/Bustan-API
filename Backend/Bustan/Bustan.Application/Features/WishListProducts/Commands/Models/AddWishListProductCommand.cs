using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.WishListProducts.Commands.Models
{
    public record AddWishListProductCommand : IRequest<Response<string>>
    {
        public string ProductId { get; set; }
    }
}
