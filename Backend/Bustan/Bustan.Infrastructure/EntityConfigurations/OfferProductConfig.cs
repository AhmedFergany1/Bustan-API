using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OfferProductConfig : IEntityTypeConfiguration<OfferProduct>
    {
        public void Configure(EntityTypeBuilder<OfferProduct> builder)
        {
            builder.ToTable("OfferProducts");

            builder.HasKey(op => op.Id);

            builder.Property(op => op.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(op => op.OfferId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(op => op.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            // Relations
            builder.HasOne(op => op.Offer)
                .WithMany(o => o.OfferProducts)
                .HasForeignKey(op => op.OfferId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(op => op.Product)
                .WithMany(p => p.OfferProducts)
                .HasForeignKey(op => op.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(op => new { op.OfferId, op.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_OfferProducts_OfferId_ProductId_Unique");

            builder.HasIndex(op => op.OfferId)
                .HasDatabaseName("IX_OfferProducts_OfferId");

            builder.HasIndex(op => op.ProductId)
                .HasDatabaseName("IX_OfferProducts_ProductId");
        }
    }
}
