using Bustan.Domain.Entities;
using Bustan.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class ReviewConfig : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .HasMaxLength(5)
                .IsRequired();

            builder.Property(f => f.Comment)
                .HasColumnType("nvarchar(500)")
                .IsRequired(false);

            builder.Property(u => u.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.EditedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(r => r.Status)
                .HasConversion<string>()
                .HasDefaultValue(ReviewStatus.Pending);

            builder.HasIndex(r => new { r.ProductId, r.AppUserId})
                .IsUnique();
        }
    }
}
