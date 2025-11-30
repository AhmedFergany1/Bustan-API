using Bustan.Application.Features.ProductImages.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.ProductImages
{
    public partial class ProductImageProfile
    {
        private void GetProductImageMapping()
        {
            CreateMap<ProductImage, ProductImageDto>();
        }
    }
}
