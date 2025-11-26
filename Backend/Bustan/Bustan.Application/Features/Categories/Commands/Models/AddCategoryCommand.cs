using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Categories.Commands.Models
{
    public record AddCategoryCommand : IRequest<Response<string>>
    {
        public string Name { get; init; }
    }
}
