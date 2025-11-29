using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Offers.Commands.Models
{
    public record ExtendOfferEndDateCommand: IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public DateTime NewEndDate { get; set; }
    }
}
