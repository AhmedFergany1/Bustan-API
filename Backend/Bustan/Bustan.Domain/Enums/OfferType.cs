namespace Bustan.Domain.Enum
{
    public enum OfferType
    {
        None = 0,
        OnlyProduct = 1,  // Discount tied to specific products
        Category = 2,     // Discount tied to category
        General = 3       // Discount applied to ALL products
    }
}
