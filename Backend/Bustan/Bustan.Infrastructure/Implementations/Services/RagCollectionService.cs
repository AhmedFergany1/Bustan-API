using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.RagCollecton.Commands.Models;
using Bustan.Application.Features.RagCollecton.Enums;
using Bustan.Application.Features.RagCollecton.Queries.Models;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class RagCollectionService : IRagCollectionService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public RagCollectionService(
            IUnitOfWorkRepository unit,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _unit = unit;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.RagCollectionRepository
                .IsExistByIdAsync(id);
        }

        public async Task<PaginatedResult<RagCollectionDto>> GetRagCollectionPaginatedAsync(
            GetRagCollectionPaginatedQuery request)
        {
            IQueryable<RagCollection> query = _unit.RagCollectionRepository
                .FindAllAsQuarable(includes: ["Files"]);

            if (request.FromDate.HasValue)
                query = query.Where(r => r.CreatedAt >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(r => r.CreatedAt <= request.ToDate);

            query = (request.SortField, request.SortDirection) switch
            {
                (RagCollectionSortField.Name, SortDirection.Asc)
                    => query.OrderBy(r => r.Name),

                (RagCollectionSortField.Name, SortDirection.Desc)
                    => query.OrderByDescending(r => r.Name),

                (RagCollectionSortField.CreatedAt, SortDirection.Asc)
                    => query.OrderBy(r => r.CreatedAt),

                (RagCollectionSortField.CreatedAt, SortDirection.Desc)
                    => query.OrderByDescending(r => r.CreatedAt),

                (RagCollectionSortField.FilesCount, SortDirection.Asc)
                    => query.OrderBy(r => r.Files.Count()),

                (RagCollectionSortField.FilesCount, SortDirection.Desc)
                    => query.OrderByDescending(r => r.Files.Count()),

                (_, SortDirection.Asc)
                    => query.OrderBy(r => r.CreatedAt),

                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            return await query
                .ProjectTo<RagCollectionDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(
                    request.PageNumber,
                    request.PageSize
                );
        }
        public async Task<RagCollectionDetailsDto> GetRagCollectionDetailsAsync(
            string colId)
        {
            var collection = await _unit.RagCollectionRepository
                .GetByIdAsync(colId) ??
                throw new NotFoundException("RagCollection", colId);

            var collectionDto = new RagCollectionDetailsDto()
            {
                Id = colId,
                Name = collection.Name,
                Description = collection.Description,
                IsPrimary = collection.IsPrimary,
                CreatedAt = collection.CreatedAt,
                UpdatedAt = collection.UpdatedAt,
                AdminId = collection.AdminId
            };

            return collectionDto;
        }
        public async Task<string> AddRagCollectionAsync(
            AddRagCollectionCommand command)
        {
            var adminId = _currentUserService.UserId;

            var ragCollection = new RagCollection()
            {
                Name = command.Name,
                Description = command.Description,
                IsPrimary = command.IsPrimary,
                AdminId = adminId
            };

            if (command.IsPrimary)
            {
                var oldPrimeCollection = await _unit.RagCollectionRepository
                    .FindAsync(c => c.IsPrimary);

                if (oldPrimeCollection != null)
                {
                    oldPrimeCollection.IsPrimary = false;
                    _unit.RagCollectionRepository.Update(oldPrimeCollection);
                }
            }else
            {
                if (!_unit.RagCollectionRepository.FindAllAsQuarable().Any())
                    ragCollection.IsPrimary = true;
            }

            var collection = await _unit.RagCollectionRepository
                .AddAsync(ragCollection);

            await _unit.CompleteAsync();

            return collection.Id;
        }

        public async Task UpdatePrimeRagCollectionAsync(
            string colId)
        {
            var adminId = _currentUserService?.UserId;

            var collection = await _unit.RagCollectionRepository
                .FindAsync(c => c.Id == colId && c.AdminId == adminId) ??
                throw new NotFoundException("RagCollection", colId);

            var oldPrimeCollection = await _unit.RagCollectionRepository
                .FindAsync(c => c.IsPrimary);

            if(oldPrimeCollection != null)
            {
                oldPrimeCollection.IsPrimary = false;
                _unit.RagCollectionRepository.Update(oldPrimeCollection);
            }

            collection.IsPrimary = true;

            _unit.RagCollectionRepository.Update(collection);

            await _unit.CompleteAsync();
        }

        public async Task DeleteRagCollectionAsync(string colId)
        {
            var adminId = _currentUserService?.UserId;

            var collection = await _unit.RagCollectionRepository
                .FindAsync(c => c.Id == colId && c.AdminId == adminId) ??
                throw new NotFoundException("RagCollection", colId);

            if (collection.IsPrimary)
            {
                var firstCollection = _unit.RagCollectionRepository
                    .FindAllAsQuarable().FirstOrDefault();

                if (firstCollection != null)
                    firstCollection.IsPrimary = true;
            }

            collection.IsDeleted = true;

            _unit.RagCollectionRepository.Update(collection);
            await _unit.CompleteAsync();
        }

        public async Task<string> GetPrimaryCollectionNameAsync()
        {
            var primeCollection = await _unit.RagCollectionRepository
                .FindAsync(c => c.IsPrimary);

            if (primeCollection == null)
                return "NoPrimeCollection";
              
            return primeCollection.Name;
        }
    }
}
