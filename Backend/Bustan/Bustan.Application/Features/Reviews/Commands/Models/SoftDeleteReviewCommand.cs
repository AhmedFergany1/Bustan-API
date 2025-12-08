

using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Reviews.Commands.Models
{
    public record SoftDeleteReviewCommand(string ReviewId)
        : IRequest<Response<string>>
    {
    }
}
