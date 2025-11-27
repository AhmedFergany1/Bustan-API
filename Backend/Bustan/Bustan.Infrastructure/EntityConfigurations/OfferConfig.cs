using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OfferConfig : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Title)
                 .HasColumnType("nvarchar(50)")
                 .IsRequired();

            builder.Property(o => o.Description)
                .HasColumnType("nvarchar(200)")
                .IsRequired();

            builder.Property(o => o.Discount)
                   .IsRequired();

            builder.Property(o => o.Type)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(o => o.StartDate)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(o => o.EndDate)
                   .HasColumnType("datetime2");

            builder.Property(o => o.Type)
                .HasConversion<string>()
                .IsRequired();

            builder.HasOne(o => o.Category)
               .WithMany(c => c.Offers)
               .HasForeignKey(o => o.CategoryId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.OfferProducts)
               .WithOne(op => op.Offer)
               .HasForeignKey(op => op.OfferId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
