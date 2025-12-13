using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class RagCollectionConfig : IEntityTypeConfiguration<RagCollection>
    {
        public void Configure(EntityTypeBuilder<RagCollection> builder)
        {
            builder.ToTable("RagCollectionFiles");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            builder.Property(c => c.Description)
               .IsRequired(false)
               .HasMaxLength(250)
               .HasColumnType("nvarchar(250)");

            builder.Property(c => c.IsPrimary)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.CreatedAt)
               .HasColumnType("datetime2")
               .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(c => c.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasMany(c => c.Files)
                .WithOne(f => f.Collection)
                .HasForeignKey(f => f.RagCollectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.AdminId);

            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}
