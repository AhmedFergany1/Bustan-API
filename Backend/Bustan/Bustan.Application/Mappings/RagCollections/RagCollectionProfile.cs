using AutoMapper;


namespace Bustan.Application.Mappings.RagCollections
{
    public partial class RagCollectionProfile : Profile
    {
        public RagCollectionProfile()
        {
            GetRagCollectionPaginatedMapping();
        }
    }
}
