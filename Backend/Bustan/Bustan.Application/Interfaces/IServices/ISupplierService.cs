using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Application.Interfaces.IServices
{
    public interface ISupplierService
    {
        Task<bool> IsNameExistAsync(string name, string? id = null);
        Task<bool> IsExistAsync(string id);
    }
}
