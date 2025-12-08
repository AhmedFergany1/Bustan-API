using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class WishlistConfig : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            builder.ToTable("Wishlists");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(w => w.AppUserId)
                .IsRequired()
                .HasMaxLength(450) 
                .HasColumnType("nvarchar(450)");

            builder.HasOne(w => w.AppUser)
                .WithOne(u => u.Wishlist)
                .HasForeignKey<Wishlist>(w => w.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(w => w.WishlistProducts)
                .WithOne(wp => wp.Wishlist)
                .HasForeignKey(wp => wp.WishlistId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(w => w.AppUserId)
               .IsUnique()
               .HasDatabaseName("IX_Wishlists_AppUserId_Unique");
        }
    }
}
