using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Products.Commands.Models
{
    public record SoftDeleteProductCommand : IRequest<Response<string>>
    {
        public string Id { get; set; }
        public SoftDeleteProductCommand(string id)
        {
            Id = id;
        }
    }
}
