using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Offers.Commands.Models
{
    public record DeleteOfferCommand(string Id) : IRequest<Response<string>>
    {
    }
}
