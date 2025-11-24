using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OfferProductConfig : IEntityTypeConfiguration<OfferProduct>
    {
        public void Configure(EntityTypeBuilder<OfferProduct> builder)
        {
            builder.HasKey(op => op.Id);
        }
    }
}
