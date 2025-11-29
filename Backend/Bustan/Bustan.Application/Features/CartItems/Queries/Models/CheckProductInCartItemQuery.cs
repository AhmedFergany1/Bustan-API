using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.CartItems.Queries.Models
{
    public record CheckProductInCartItemQuery(string AppUserId, string ProductId)
        : IRequest<Response<bool>>
    {
    }
}
