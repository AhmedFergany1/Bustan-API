using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class WishlistProductConfig : IEntityTypeConfiguration<WishlistProduct>
    {
        public void Configure(EntityTypeBuilder<WishlistProduct> builder)
        {
            builder.HasKey(wp => wp.Id);

            builder.Property(wp => wp.AddedAt)
               .HasColumnType("datetime2")
               .HasDefaultValueSql("GETDATE()");

            builder.HasOne(wp => wp.Wishlist)
                .WithMany(w => w.WishlistProducts)
                .HasForeignKey(wp => wp.WishlistId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enforce one Wishlist can't contain the same product twice
            builder.HasIndex(wp => new { wp.WishlistId, wp.ProductId })
                .IsUnique();
        }
    }
}
