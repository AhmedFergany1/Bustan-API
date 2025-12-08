using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Bustan.Infrastructure.EntityConfigurations
{
    public class ProductImageConfig : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("ProductImages");

            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(pi => pi.ImageUrl)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnType("nvarchar(300)");

            builder.Property(pi => pi.IsPrimary)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(pi => pi.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(pi => pi.ProductId)
                .HasDatabaseName("IX_ProductImages_ProductId");

            builder.HasIndex(pi => new { pi.ProductId, pi.IsPrimary })
                .IsUnique()
                .HasDatabaseName("IX_ProductImages_ProductId_IsPrimary");
        }
    }
}
