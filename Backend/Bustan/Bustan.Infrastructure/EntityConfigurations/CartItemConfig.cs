using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class CartItemConfig : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.Quantity)
               .IsRequired();

            builder.Property(ci => ci.UnitPrice)
               .HasColumnType("decimal(18,2)");

            builder.Property(ci => ci.SubTotal)
               .HasColumnType("decimal(18,2)");
        }
    }
}
