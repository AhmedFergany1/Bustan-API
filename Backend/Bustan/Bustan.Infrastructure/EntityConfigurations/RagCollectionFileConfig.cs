using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class RagCollectionFileConfig : IEntityTypeConfiguration<RagCollectionFile>
    {
        public void Configure(EntityTypeBuilder<RagCollectionFile> builder)
        {
            builder.ToTable("RagCollections");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            builder.Property(f => f.FileUrl)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            builder.Property(f => f.UploadedAt)
               .HasColumnType("datetime2")
               .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(f => f.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(f => f.RagCollectionId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.HasIndex(f => f.RagCollectionId);
        }
    }
}
