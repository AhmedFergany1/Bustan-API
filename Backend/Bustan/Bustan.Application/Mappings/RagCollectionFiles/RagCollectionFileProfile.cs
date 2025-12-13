using AutoMapper;


namespace Bustan.Application.Mappings.RagCollectionFiles
{
    public partial class RagCollectionFileProfile : Profile
    {
        public RagCollectionFileProfile()
        {
            GetRagCollectionFilesPaginatedMapping();
            GetRagCollectionFileDetailsMapping();
        }
    }
}
