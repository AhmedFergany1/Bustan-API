using Bustan.Application.Common.Bases;
using Bustan.Domain.Enum;
using MediatR;

namespace Bustan.Application.Features.Offers.Commands.Models
{
    public record AddOfferCommand : IRequest<Response<string>>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Discount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public OfferType Type { get; set; }
        public string? CategoryId { get; set; }
    }
}
