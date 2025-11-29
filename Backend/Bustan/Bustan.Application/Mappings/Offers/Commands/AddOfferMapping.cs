using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Offers
{
    public partial class OfferProfile
    {
        private void AddOfferMapping()
        {
            CreateMap<AddOfferCommand, Offer>();
        }
    }
}

