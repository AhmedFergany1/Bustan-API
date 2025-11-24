using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Domain.Entities
{
    public class ProductImage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ImageUrl { get; set; }
        public bool IsPrimary { get; set; } = false;
        public string ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}
