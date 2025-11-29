using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.OfferProducts.Commands.Models
{
    public record DeleteProductFromOfferCommand(string OfferId, string ProductId)
        : IRequest<Response<string>>
    {
    }
}
