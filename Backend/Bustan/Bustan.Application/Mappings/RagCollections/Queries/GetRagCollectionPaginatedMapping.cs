using AutoMapper;
using Bustan.Application.Features.RagCollecton.Queries.Results;
using Bustan.Domain.Entities;


namespace Bustan.Application.Mappings.RagCollections
{
    public partial class RagCollectionProfile
    {
        private void GetRagCollectionPaginatedMapping()
        {
            CreateMap<RagCollection, RagCollectionDto>();
        }
    }
}
