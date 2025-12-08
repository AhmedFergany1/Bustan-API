using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class WishlistProductConfig : IEntityTypeConfiguration<WishlistProduct>
    {
        public void Configure(EntityTypeBuilder<WishlistProduct> builder)
        {
            builder.ToTable("WishlistProducts");

            builder.HasKey(wp => wp.Id);
            builder.Property(wp => wp.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(wp => wp.AddedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(wp => wp.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(wp => wp.WishlistId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            // Relations
            builder.HasOne(wp => wp.Wishlist)
                .WithMany(w => w.WishlistProducts)
                .HasForeignKey(wp => wp.WishlistId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(wp => wp.Product)
                .WithMany(p => p.WishlistProducts)
                .HasForeignKey(wp => wp.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(wp => new { wp.WishlistId, wp.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_WishlistProducts_WishlistId_ProductId_Unique");

            builder.HasIndex(wp => wp.WishlistId)
                .HasDatabaseName("IX_WishlistProducts_WishlistId");

            builder.HasIndex(wp => wp.ProductId)
                .HasDatabaseName("IX_WishlistProducts_ProductId");

            builder.HasIndex(wp => wp.AddedAt)
                .HasDatabaseName("IX_WishlistProducts_AddedAt");
        }
    }
}
