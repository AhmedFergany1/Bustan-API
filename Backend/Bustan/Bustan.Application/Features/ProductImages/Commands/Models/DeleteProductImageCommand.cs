using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.ProductImages.Commands.Models
{
    public record DeleteProductImageCommand(string ProductId, string ImageId)
        : IRequest<Response<string>>
    {
    }
}
