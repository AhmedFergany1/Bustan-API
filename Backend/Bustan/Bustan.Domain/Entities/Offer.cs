using Bustan.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bustan.Domain.Entities
{
    public class Offer
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Description { get; set; }
        public int Discount { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; }
        public OfferType Type { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string? CategoryId { get; set; }
        public virtual Category Category { get; set; }
     
        public virtual ICollection<OfferProduct> OfferProducts { get; set; } = new HashSet<OfferProduct>();

        [NotMapped]
        public bool IsActive =>
            DateTime.UtcNow >= StartDate &&
            DateTime.UtcNow <= EndDate;
    }
}
