using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Categories.Commands.Models
{
    public record DeleteCategoryCommand: IRequest<Response<string>>
    {
        public string Id { get; init; }
        public DeleteCategoryCommand(string id)
        {
            Id = id;
        }
    }
}
