using AutoMapper;

namespace Bustan.Application.Mappings.Products
{
    public partial class ProductProfile : Profile
    {
        public ProductProfile()
        {
            GetProductByIdMapping();
            AddProductMapping();
            UpdateProductMapping();
            GetAdminProductPaginatedMapping();
            GetPublicProductPaginatedMapping();
            GetAdminProductDetailsMapping();
            GetPublicProductDetailsMapping();
        }
    }
}
