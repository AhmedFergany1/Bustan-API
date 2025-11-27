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
    public class SupplierConfig : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.Property(s => s.Name)
              .HasColumnType("nvarchar(50)")
              .IsRequired();

            builder.Property(s => s.Notes)
              .HasColumnType("nvarchar(200)")
              .IsRequired(false);

            builder.Property(s => s.PhoneNumber)
              .HasColumnType("nvarchar(20)")
              .IsRequired();

            builder.Property(s => s.Address)
                 .HasColumnType("nvarchar(100)")
                 .IsRequired();

            builder.Property(s => s.Email)
                 .HasColumnType("nvarchar(100)")
                 .IsRequired(false);
        }
    }
}
