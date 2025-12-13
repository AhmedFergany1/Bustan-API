using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class AdminHistoryConfig : IEntityTypeConfiguration<AdminHistory>
    {
        public void Configure(EntityTypeBuilder<AdminHistory> builder)
        {
            builder.ToTable("AdminHistories");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");
            
            builder.Property(a => a.Role)
                 .IsRequired()
                 .HasMaxLength(20)
                 .HasColumnType("nvarchar(20)");

            builder.Property(a => a.Content)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnType("nvarchar(2000)");

            builder.Property(a => a.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.DeletedAt)
                .IsRequired(false);

            builder.Property(a => a.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasOne(a => a.Admin)
                .WithMany(ap => ap.AdminHistories)
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.AdminId);

            builder.HasQueryFilter(a => a.IsDeleted);
        }
    }
}
