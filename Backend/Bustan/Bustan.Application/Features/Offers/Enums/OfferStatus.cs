

namespace Bustan.Application.Features.Offers.Enums
{
    public enum OfferStatus
    {
        All,
        Active,       // startDate <= now && endDate >= now && isActive = true
        ComingSoon,   // startDate > now
        Expired       // endDate < now
    }
}
