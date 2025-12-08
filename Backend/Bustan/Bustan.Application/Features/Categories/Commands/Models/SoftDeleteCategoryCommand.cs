using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Categories.Commands.Models
{
    public record SoftDeleteCategoryCommand: IRequest<Response<string>>
    {
        public string Id { get; init; }
        public SoftDeleteCategoryCommand(string id)
        {
            Id = id;
        }
    }
}
