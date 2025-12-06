using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Features.Offers.Enums;
using Bustan.Application.Features.Offers.Queries.Models;
using Bustan.Application.Features.Offers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class OfferService : IOfferService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public OfferService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.OfferRepository
                .IsExistByIdAsync(id);
        }

        public async Task<string> AddOfferAsync(AddOfferCommand command)
        {
            var offer = _mapper.Map<Offer>(command);
            await _unit.OfferRepository.AddAsync(offer);

            await _unit.CompleteAsync();

            return offer.Id;
        }

        public async Task<string> UpdateOfferAsync(UpdateOfferCommand command)
        {
            var offer = await _unit.OfferRepository
               .GetByIdAsync(command.Id) ??
               throw new NotFoundException("Offer", command.Id);

            _mapper.Map(command, offer);
            _unit.OfferRepository.Update(offer);

            await _unit.CompleteAsync();

            return offer.Id;
        }
        public async Task DeleteOfferAsync(string id)
        {
            var offer = await _unit.OfferRepository
                .GetByIdAsync(id) ??
                throw new NotFoundException("Offer", id);

            _unit.OfferRepository.Delete(offer);

            await _unit.CompleteAsync();
        }
        public async Task<OfferDto> GetOfferByIdAsync(string id)
        { 
            var offer = await _unit.OfferRepository.GetByIdAsync(id) ??
                throw new NotFoundException("Offer", id);

            var offerDto = _mapper.Map<OfferDto>(offer);

            return offerDto;
        }

        public async Task<PaginatedResult<OfferDto>> GetOfferListPaginatedAsync(
            GetOfferListPaginatedQuery query)
        {
            var term = query.SearchTerm?.Trim();
            var now = DateTime.UtcNow;

            IQueryable<Offer> queryableOffers = _unit.OfferRepository
                .FindAllAsQuarable(o =>
                (
                    query.IsActive == null || 
                    (query.IsActive == true && o.EndDate >= now && o.StartDate <= now) ||
                    (query.IsActive == false && o.EndDate < now)
                ) &&
                (
                    string.IsNullOrWhiteSpace(term) ||
                    o.Title.Contains(term) ||
                    o.Category.Name.StartsWith(term)
                ), ["Category"]);

            queryableOffers = (query.OrderField, query.OrderBy)
                switch
            {
                (OfferSortField.Title, SortDirection.Asc) =>
                    queryableOffers.OrderBy(o => o.Title),
                (OfferSortField.Title, SortDirection.Desc) =>
                    queryableOffers.OrderByDescending(o => o.Title),

                (OfferSortField.DiscountPercentage, SortDirection.Asc) =>
                    queryableOffers.OrderBy(o => o.Discount),
                (OfferSortField.DiscountPercentage, SortDirection.Desc) =>
                    queryableOffers.OrderByDescending(o => o.Discount),

                (OfferSortField.StartDate, SortDirection.Asc) =>
                    queryableOffers.OrderBy(o => o.StartDate),
                (OfferSortField.StartDate, SortDirection.Desc) =>
                    queryableOffers.OrderByDescending(o => o.StartDate),

                (OfferSortField.EndDate, SortDirection.Asc) =>
                    queryableOffers.OrderBy(o => o.EndDate),
                (OfferSortField.EndDate, SortDirection.Desc) =>
                    queryableOffers.OrderByDescending(o => o.EndDate),

                (OfferSortField.Active, SortDirection.Asc) =>
                    queryableOffers.OrderBy(o => o.EndDate >= now && o.StartDate <= now),
                (OfferSortField.Active, SortDirection.Desc) =>
                    queryableOffers.OrderByDescending(o => o.EndDate >= now && o.StartDate <= now),

                _ => queryableOffers.OrderByDescending(o => o.EndDate >= now),
            };

            var paginated = await queryableOffers
                   .ProjectTo<OfferDto>(_mapper.ConfigurationProvider)
                   .ToPaginatedListAsync(query.PageNumber, query.PageSize);

            return paginated;
        }

        public async Task ExtendOfferEndDate(ExtendOfferEndDateCommand command)
        {
            var offer = await _unit.OfferRepository
                .GetByIdAsync(command.Id) ??
                throw new NotFoundException("Offer", command.Id);

            offer.EndDate = command.NewEndDate;

            _unit.OfferRepository.Update(offer);
            await _unit.CompleteAsync();
        }

    }
}
