using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class CartConfig : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .IsRequired()
                .HasMaxLength(36)               
                .HasColumnType("nvarchar(36)");

            builder.Property(c => c.TotalPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.AppUserId)
                .IsRequired()
                .HasMaxLength(450)             
                .HasColumnType("nvarchar(450)");

            builder.HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.AppUserId)
                .IsUnique()
                .HasDatabaseName("IX_Carts_AppUserId_Unique");
        }
    }
}
