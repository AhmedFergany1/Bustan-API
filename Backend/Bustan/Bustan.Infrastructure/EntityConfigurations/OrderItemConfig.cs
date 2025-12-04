using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(oi => oi.Id);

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

            builder.HasIndex(oi => oi.OrderId);
            builder.HasIndex(oi => oi.ProductId);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_OrderItem_Discount_Percentage",
                    "Discount >= 0 AND Discount <= 100");
            });
        }
    }
}
