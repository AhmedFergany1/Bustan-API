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
            builder.ToTable("Reviews");

            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(r => r.Rating)
                .IsRequired();

            builder.Property(r => r.Comment)
                .IsRequired(false)
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            builder.Property(r => r.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(r => r.EditedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(r => r.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .HasDefaultValue(ReviewStatus.Pending);

            builder.Property(r => r.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(r => r.ProductId)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(r => r.AppUserId)
                .IsRequired()
                .HasMaxLength(450) 
                .HasColumnType("nvarchar(450)");

            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(r => r.AppUser)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(r => new { r.ProductId, r.AppUserId })
                .IsUnique()
                .HasDatabaseName("IX_Reviews_Product_User_Unique");

            builder.HasIndex(r => new { r.ProductId, r.CreatedAt })
                .HasDatabaseName("IX_Reviews_ProductId_CreatedAt");

            builder.HasIndex(r => r.Status)
                .HasDatabaseName("IX_Reviews_Status");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Reviews_Rating_Range",
                    "Rating >= 1 AND Rating <= 5");
            });

            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}
