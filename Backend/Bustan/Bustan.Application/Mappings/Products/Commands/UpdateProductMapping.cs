using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Products
{
    public partial class ProductProfile
    {
        private void UpdateProductMapping()
        {
            CreateMap<UpdateProductCommand, Product>();
        }
    }
}
