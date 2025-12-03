using Bustan.Application.Common.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bustan.Application.Features.Categories.Commands.Models
{
    public record AddCategoryCommand : IRequest<Response<string>>
    {
        public string Name { get; init; }
        public IFormFile File { get; init; }
    }
}
