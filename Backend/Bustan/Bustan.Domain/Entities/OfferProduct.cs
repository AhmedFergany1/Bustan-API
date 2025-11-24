namespace Bustan.Domain.Entities
{
    public class OfferProduct
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OfferId { get; set; }
        public virtual Offer Offer { get; set; }
        public string ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}
