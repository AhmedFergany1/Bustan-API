using AutoMapper;

namespace Bustan.Application.Mappings.Orders
{
    public partial class OrderProfile: Profile
    {
        public OrderProfile()
        {
            AddOrderItemMapping();
            GetOrderListPaginatedMapping();
        }
    }
}
