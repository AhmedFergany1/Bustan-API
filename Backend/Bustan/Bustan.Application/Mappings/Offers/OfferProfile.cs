using AutoMapper;


namespace Bustan.Application.Mappings.Offers
{
    public partial class OfferProfile : Profile
    {
        public OfferProfile()
        {
            AddOfferMapping();
            UpdateOfferMapping();
            GetOfferByIdMapping();
        }
    }
}
