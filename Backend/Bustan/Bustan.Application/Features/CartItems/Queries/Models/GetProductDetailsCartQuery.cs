using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.CartItems.Queries.Models
{
    public record GetProductDetailsCartQuery(string CartId)
        : IRequest<Response<UserProductDetailsDto>>
    {
    }
}
