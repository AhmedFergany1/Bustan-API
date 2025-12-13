using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class UserHistoryConfig : IEntityTypeConfiguration<UserHistory>
    {
        public void Configure(EntityTypeBuilder<UserHistory> builder)
        {
            builder.ToTable("UserHistories");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");
            
            builder.Property(u => u.Role)
                 .IsRequired()
                 .HasMaxLength(20)
                 .HasColumnType("nvarchar(20)");

            builder.Property(u => u.Content)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnType("nvarchar(2000)");

            builder.Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(u => u.DeletedAt)
                .IsRequired(false);

            builder.Property(u => u.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasOne(u => u.User)
                .WithMany(ap => ap.UserHistories)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(u => u.UserId);

            builder.HasQueryFilter(u => u.IsDeleted);
        }
    }
}
