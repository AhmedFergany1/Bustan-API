

namespace Bustan.Application.Features.Products.Helpers
{
    public record ActiveOfferDictionaries(
        Dictionary<string, int> ProductOffers,
        Dictionary<string, int> CategoryOffers,
        int? GeneralOfferDiscount
    );
}
