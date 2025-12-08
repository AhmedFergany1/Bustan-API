using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Features.Suppliers.Enums;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public SupplierService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.SupplierRepository
                .IsExistByIdAsync(id);
        }

        public Task<bool> IsNameExistAsync(string name, string? id = null)
        {
            if (id is not null)
            {
                return _unit.SupplierRepository
                    .IsExistAsync(s => s.Name.Contains(name) && s.Id != id);
            }
            return _unit.SupplierRepository
                .IsExistAsync(s => s.Name.Contains(name));
        }

        public async Task<SupplierDto?> GetByIdAsync(string id)
        {
            var supplier = await _unit.SupplierRepository
                .GetByIdAsync(id);

            if (supplier is null)
                return null;

            var supplierDto = _mapper.Map<SupplierDto>(supplier);
            return supplierDto;
        }

        public async Task<PaginatedResult<SupplierDto>> GetSupplierDtoPaginatedResponse(
            GetSupplierListPaginatedQuery request)
        {
            IQueryable<Supplier> queryableSuppliers;

            queryableSuppliers = string.IsNullOrWhiteSpace(request.SearchTerm) ?
             _unit.SupplierRepository
                .FindAllAsQuarable(includes: ["Products"])
             :
             _unit.SupplierRepository
                .FindAllAsQuarable(p =>
                    p.Name.Contains(request.SearchTerm.Trim()) ||
                    p.PhoneNumber.StartsWith(request.SearchTerm.Trim()) ||
                    p.Address.Contains(request.SearchTerm.Trim()), ["Products"]
                );

            queryableSuppliers = (request.OrderField)
                switch
            {
                SupplierSortField.ProductsCount => request.OrderBy == SortDirection.Asc ?
                    queryableSuppliers.OrderBy(s => s.Products.Count) :
                    queryableSuppliers.OrderByDescending(s => s.Products.Count),

                SupplierSortField.Name => request.OrderBy == SortDirection.Asc ?
                    queryableSuppliers.OrderBy(s => s.Name) :
                    queryableSuppliers.OrderByDescending(s => s.Name),

                SupplierSortField.Address => request.OrderBy == SortDirection.Asc ?
                    queryableSuppliers.OrderBy(s => s.Address) :
                    queryableSuppliers.OrderByDescending(s => s.Address),

                _ => queryableSuppliers.OrderBy(s => s.Products.Count),
            };

            var paginated = await queryableSuppliers
                   .ProjectTo<SupplierDto>(_mapper.ConfigurationProvider)
                   .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return paginated;
        }

        public async Task<List<SupplierDto>> GetAllSuppliersAsync()
        {
            var suppliers = await _unit.SupplierRepository
                .FindAllAsQuarable()
                .ProjectTo<SupplierDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return suppliers;
        }

        public async Task<string> AddSupplierAsync(
            AddSupplierCommand supplierCommand)
        {
            var supplier = _mapper.Map<Supplier>(supplierCommand);

            await _unit.SupplierRepository.AddAsync(supplier);
            await _unit.CompleteAsync();

            return supplier.Id;
        }

        public async Task UpdateSupplierAsync(
            UpdateSupplierCommand supplierCommand)
        {
            var supplier = await _unit.SupplierRepository
                .GetByIdAsync(supplierCommand.Id) ??
                throw new NotFoundException("Supplier", supplierCommand.Id);

            _mapper.Map(supplierCommand, supplier);

            _unit.SupplierRepository.Update(supplier);
            await _unit.CompleteAsync();
        }

        public async Task DeleteSupplierAsync(string id)
        {
            var supplier = await _unit.SupplierRepository
                .GetByIdAsync(id) ??
                throw new NotFoundException("Supplier", id);

            _unit.SupplierRepository.Delete(supplier);
            await _unit.CompleteAsync();
        }

        public async Task SoftDeleteSupplierAsync(string id)
        {
            var supplier = await _unit.SupplierRepository
                .GetByIdAsync(id) ??
                throw new NotFoundException("Supplier", id);

            supplier.IsDeleted = true;
            _unit.SupplierRepository.Update(supplier);
            await _unit.CompleteAsync();
        }
    }
}
