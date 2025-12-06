using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Reviews.Commands.Models
{
    public record AddReviewCommand : IRequest<Response<string>>
    {
        public int Rating { get; init; }
        public string? Comment { get; init; }
        public string ProductId { get; init; } = null!;
    }
}
