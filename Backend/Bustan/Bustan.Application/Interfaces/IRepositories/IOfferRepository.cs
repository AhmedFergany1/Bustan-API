using Bustan.Application.Features.Products.Helpers;
using Bustan.Application.Interfaces.IRepositories.Generic;
using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IRepositories
{
    public interface IOfferRepository : IGenericRepository<Offer>
    {
        Task<Offer?> GetActiveOfferByCategoryAsync(string catId);
        Task<Offer?> GetGeneralActiveOfferAsync();
        Task<Offer?> GetActiveOfferByProductAsync(string id);
        Task<ActiveOfferDictionaries> GetDictionariesActiveOffersAsync();
    }
}
