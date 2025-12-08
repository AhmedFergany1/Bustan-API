using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class CartItemConfig : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");

            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(ci => ci.Quantity)
                .IsRequired();

            builder.Property(ci => ci.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(ci => ci.SubTotal)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(ci => ci.CartId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(ci => ci.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            // Relations
            builder.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict); 


            builder.HasIndex(ci => ci.CartId)
                .HasDatabaseName("IX_CartItems_CartId");

            builder.HasIndex(ci => ci.ProductId)
                .HasDatabaseName("IX_CartItems_ProductId");

            builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_CartItems_CartId_ProductId_Unique");

            builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IncludeProperties(ci => 
                    new { ci.Quantity, ci.UnitPrice, ci.SubTotal });
        }
    }
}
