
using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Reviews.Commands.Models
{
    public record class EditReviewCommand 
        : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string ReviewId { get; set; } = string.Empty;
        public int NewRating { get; set; }
        public string? NewComment { get; set; }
    }
}
