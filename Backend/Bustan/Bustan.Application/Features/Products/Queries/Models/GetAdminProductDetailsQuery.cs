using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Products.Queries.Models
{
    public record GetAdminProductDetailsQuery(string Id)
        : IRequest<Response<AdminProductDetailsDto>>
    {
    }
}
