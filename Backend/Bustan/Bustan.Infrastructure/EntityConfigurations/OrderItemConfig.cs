using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(oi => oi.Id);
            builder.Property(oi => oi.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(oi => oi.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(oi => oi.UnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(oi => oi.FinalUnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(oi => oi.SubTotal)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(oi => oi.FinalSubTotal)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(oi => oi.Discount)
                .HasPrecision(5, 2)   
                .HasDefaultValue(0);

            builder.Property(oi => oi.DiscountAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0);

            builder.Property(oi => oi.OrderId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(oi => oi.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(oi => oi.OrderId)
                .HasDatabaseName("IX_OrderItems_OrderId");
            builder.HasIndex(oi => oi.ProductId)
                .HasDatabaseName("IX_OrderItems_ProductId");

            builder.HasIndex(oi => new { oi.OrderId, oi.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_OrderItems_OrderId_ProductId_Unique");

            builder.ToTable(t => 
            { 
                t.HasCheckConstraint("CK_OrderItem_Discount_Percentage", "Discount >= 0 AND Discount <= 100"); 
            });
        }
    }
}
