using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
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
        Task<SupplierDto?> GetByIdAsync(string id);
        Task<PaginatedResult<SupplierDto>> GetSupplierDtoPaginatedResponse(GetSupplierListPaginatedQuery request);
        Task<List<SupplierDto>> GetAllSuppliersAsync();
        Task<string> AddSupplierAsync(AddSupplierCommand supplierCommand);
        Task UpdateSupplierAsync(UpdateSupplierCommand supplierCommand);
        Task DeleteSupplierAsync(string id);
        Task SoftDeleteSupplierAsync(string id);
    }
}
