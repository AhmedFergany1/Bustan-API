using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public partial class AppUserConfig : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.FName)
                .HasColumnType("nvarchar(20)")
                .IsRequired();

            builder.Property(u => u.LName)
               .HasColumnType("nvarchar(20)")
               .IsRequired();

            builder.Property(u => u.City)
                .HasColumnType("nvarchar(20)")
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasMany(u => u.Orders)
              .WithOne(d => d.AppUser)
              .HasForeignKey(d => d.AppUserId)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Reviews)
              .WithOne(r => r.AppUser)
              .HasForeignKey(r => r.AppUserId)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Cart)
                .WithOne(c => c.AppUser)
                .HasForeignKey<Cart>(c => c.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Wishlist)
                .WithOne(wp => wp.AppUser)
                .HasForeignKey<Wishlist>(wp => wp.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
