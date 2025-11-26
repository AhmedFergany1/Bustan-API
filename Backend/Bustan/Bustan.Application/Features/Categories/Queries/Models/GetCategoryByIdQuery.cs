using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Categories.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Categories.Queries.Models
{
    public record GetCategoryByIdQuery : IRequest<Response<CategoryDto>>
    {
        public string Id { get; set; }
        public GetCategoryByIdQuery(string id)
        {
            Id = id;
        }
    }
}
