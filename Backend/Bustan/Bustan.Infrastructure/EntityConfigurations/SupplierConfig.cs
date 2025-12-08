using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Bustan.Infrastructure.EntityConfigurations
{
    public class SupplierConfig : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            builder.Property(s => s.Notes)
                .IsRequired(false)
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            builder.Property(s => s.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            builder.Property(s => s.Address)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");

            builder.Property(s => s.Email)
                .IsRequired(false)
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            builder.Property(s => s.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasMany(s => s.Products)
                .WithOne(p => p.Supplier)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => s.Name)
                .HasDatabaseName("IX_Suppliers_Name");

            builder.HasIndex(s => s.PhoneNumber)
                .IsUnique() 
                .HasDatabaseName("IX_Suppliers_PhoneNumber");

            builder.HasIndex(s => s.Email)
                .IsUnique(false) 
                .HasDatabaseName("IX_Suppliers_Email");

            builder.HasIndex(s => new { s.Name, s.PhoneNumber })
                .HasDatabaseName("IX_Suppliers_Name_Phone");

            builder.HasQueryFilter(s => !s.IsDeleted);
        }
    }
}
