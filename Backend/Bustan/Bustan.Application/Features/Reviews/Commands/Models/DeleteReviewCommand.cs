

using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Reviews.Commands.Models
{
    public record DeleteReviewCommand(string ReviewId)
        : IRequest<Response<string>>
    {
    }
}
