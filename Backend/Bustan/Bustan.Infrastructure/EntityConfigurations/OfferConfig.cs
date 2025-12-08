using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bustan.Infrastructure.EntityConfigurations
{
    public class OfferConfig : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.ToTable("Offers");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(o => o.Title)
                .IsRequired()
                .HasMaxLength(100)                
                .HasColumnType("nvarchar(100)");

            builder.Property(o => o.Description)
                .IsRequired(false)                
                .HasMaxLength(500)                
                .HasColumnType("nvarchar(500)");

            builder.Property(o => o.Discount)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(o => o.Type)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            builder.Property(o => o.StartDate)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(o => o.EndDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(o => o.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(o => o.CategoryId)
                .IsRequired(false)
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            // Relations
            builder.HasOne(o => o.Category)
                .WithMany(c => c.Offers)
                .HasForeignKey(o => o.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(o => o.OfferProducts)
                .WithOne(op => op.Offer)
                .HasForeignKey(op => op.OfferId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(o => o.EndDate)
                .HasDatabaseName("IX_Offers_EndDate");

            builder.HasIndex(o => new { o.Type, o.StartDate, o.EndDate })
                .HasDatabaseName("IX_Offers_Type_Start_End");

            builder.HasIndex(o => o.CategoryId)
                .HasDatabaseName("IX_Offers_CategoryId");

            builder.HasIndex(o => o.Discount)
                .HasDatabaseName("IX_Offers_Discount");

            builder.HasQueryFilter(o => !o.IsDeleted);

        }
    }
}
