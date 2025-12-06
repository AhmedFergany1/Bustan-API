using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderDate)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(o => o.UpdatedAt)
                   .HasColumnType("datetime2")
                   .IsRequired(false);

            builder.Property(o => o.Status)
               .HasConversion<string>()
               .HasMaxLength(10);

            builder.Property(o => o.TotalOrder)
               .HasColumnType("decimal(18,2)");

            builder.Property(o => o.DeliveryFee)
                .HasColumnType("decimal(18,2)");

            builder.Property(o => o.FinalOrder)
                .HasColumnType("decimal(18,2)");

            builder.Property(o => o.Address)
                 .HasColumnType("nvarchar(300)")
                 .IsRequired();

            builder.Property(o => o.PhoneNumber)
                .HasColumnType("nvarchar(15)")
                .IsRequired();

            builder.Property(o => o.PdfUrl)
                .HasColumnType("nvarchar(255)")
                .IsRequired(false);

            builder.HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
