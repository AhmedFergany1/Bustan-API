using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100)               
                .HasColumnType("nvarchar(100)");

            builder.Property(c => c.ImageUrl)
                .IsRequired(false)              
                .HasMaxLength(300)
                .HasColumnType("nvarchar(300)");

            builder.Property(c => c.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasIndex(c => c.Name)
                .HasDatabaseName("IX_Categories_Name")
                .IsUnique(); 

            builder.HasIndex(c => c.CreatedAt)
                .HasDatabaseName("IX_Categories_CreatedAt");

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
