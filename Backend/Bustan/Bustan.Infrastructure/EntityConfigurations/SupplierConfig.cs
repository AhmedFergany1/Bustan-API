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
              .HasColumnType("varchar(50)")
              .IsRequired();

            builder.Property(s => s.Notes)
              .HasColumnType("varchar(200)")
              .IsRequired(false);

            builder.Property(s => s.PhoneNumber)
              .HasColumnType("varchar(20)")
              .IsRequired();

            builder.Property(s => s.Address)
                 .HasColumnType("varchar(100)")
                 .IsRequired();

            builder.Property(s => s.Email)
                 .HasColumnType("varchar(100)")
                 .IsRequired(false);
        }
    }
}
