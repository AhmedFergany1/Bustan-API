using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public partial class AppUserConfig : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.ToTable("AspNetUsers"); 

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FName)
                .IsRequired()
                .HasMaxLength(20)            
                .HasColumnType("nvarchar(20)");

            builder.Property(u => u.LName)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            builder.Property(u => u.City)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            builder.Property(u => u.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(u => u.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(u => u.IsBlocked)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(u => u.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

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

            builder.HasMany(u => u.RagCollections)
                .WithOne(c => c.Admin)
                .HasForeignKey(wp => wp.AdminId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(u => new { u.IsBlocked, u.CreatedAt })
                .HasDatabaseName("IX_Users_IsBlocked_CreatedAt");

            builder.HasIndex(u => u.CreatedAt)
                .HasDatabaseName("IX_Users_CreatedAt");

            builder.HasQueryFilter(u => !u.IsDeleted);
        }
    }
}
