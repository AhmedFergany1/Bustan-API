using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Features.Offers.Queries.Models;
using Bustan.Application.Features.Offers.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IOfferService
    {
        Task<bool> IsExistAsync(string id);
        Task<string> AddOfferAsync(AddOfferCommand command);
        Task<string> UpdateOfferAsync(UpdateOfferCommand command);
        Task DeleteOfferAsync(string id);
        Task SoftDeleteOfferAsync(string id);
        Task<OfferDto> GetOfferByIdAsync(string id);
        Task<PaginatedResult<OfferDto>> GetOfferListPaginatedAsync(GetOfferListPaginatedQuery query);
        Task ExtendOfferEndDate(ExtendOfferEndDateCommand command);
    }
}
