using Bustan.Application.Common.Bases;
using MediatR;


namespace Bustan.Application.Features.WishListProducts.Commands.Models
{
    public record AddWishListProductCommand
        : IRequest<Response<string>>
    {
        public string ProductId { get; set; }
    }
}
