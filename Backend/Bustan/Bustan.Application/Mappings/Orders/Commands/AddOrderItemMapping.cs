using Bustan.Application.Features.Orders.Commands.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Mappings.Orders
{
    public partial class OrderProfile
    {
        private void AddOrderItemMapping()
        {
            CreateMap<OrderItem, OrderItemDetailsDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name));

            CreateMap<Order, OrderDetailsDto>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.OrderItems))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }

}
