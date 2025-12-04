using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Domain.Enum
{
    public enum OrderStatus
    {
        Pending = 1,     // لسه داخل
        Confirmed = 2,   // الأدمن قبله
        Preparing = 3,   // بيتجهز
        Shipped = 4,     // في الطريق
        Delivered = 5,  // تم التسليم
        Cancelled = 6,
        Returned = 7
    }
}
