using Bustan.Application.Features.Orders.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.Orders
{
    public partial class OrderProfile
    {
        private void GetOrderListPaginatedMapping()
        {
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
