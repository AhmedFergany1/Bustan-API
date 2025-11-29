using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Features.Offers.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Offers
{
    public partial class OfferProfile
    {
        private void GetOfferByIdMapping()
        {
            CreateMap<Offer, OfferDto>()
                .ForMember(d => d.Type,
                    opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(des => des.CategoryName,
                    opt => opt.MapFrom(src => 
                         src.Category != null ? src.Category.Name : null
                    )
                );
        }
    }
}
