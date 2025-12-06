using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Reviews.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Reviews.Queries.Models
{
    public record GetAdminReviewDetailsQuery(string ReviewId)
        :IRequest<Response<ReviewAdminDetailsDto>>
    {
    }
}
