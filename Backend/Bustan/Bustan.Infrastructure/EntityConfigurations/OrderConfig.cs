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
            builder.ToTable("Orders");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(o => o.OrderDate)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(o => o.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(o => o.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            builder.Property(o => o.TotalOrder)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(o => o.DeliveryFee)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(o => o.FinalOrder)
                .HasColumnType("decimal(18,2)")
                .HasComputedColumnSql("[TotalOrder] + [DeliveryFee]");

            builder.Property(o => o.Address)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnType("nvarchar(300)");

            builder.Property(o => o.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            builder.Property(o => o.PdfUrl)
                .IsRequired(false)
                .HasMaxLength(255)
                .HasColumnType("nvarchar(255)");

            builder.Property(o => o.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(o => o.AppUserId)
                .IsRequired()
                .HasMaxLength(450) 
                .HasColumnType("nvarchar(450)");

            builder.HasOne(o => o.AppUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(o => new { o.AppUserId, o.OrderDate })
                .HasDatabaseName("IX_Orders_AppUserId_OrderDate");

            builder.HasIndex(o => o.OrderDate)
                .HasDatabaseName("IX_Orders_OrderDate");

            builder.HasIndex(o => o.Status)
                .HasDatabaseName("IX_Orders_Status");

            builder.HasIndex(o => o.PhoneNumber)
                .HasDatabaseName("IX_Orders_PhoneNumber");

            builder.HasQueryFilter(o => !o.IsDeleted);
        }
    }
}
