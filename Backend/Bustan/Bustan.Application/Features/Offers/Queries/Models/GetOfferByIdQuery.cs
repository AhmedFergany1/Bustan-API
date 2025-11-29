using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Offers.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Offers.Queries.Models
{
    public record GetOfferByIdQuery(string Id) : IRequest<Response<OfferDto>>
    {
    }
}
