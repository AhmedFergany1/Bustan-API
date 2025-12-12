using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Categories.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Categories.Queries.Models
{
    public record GetCategoryListQuery 
        : IRequest<Response<IEnumerable<CategoryDto>>>
    {
    }
}
