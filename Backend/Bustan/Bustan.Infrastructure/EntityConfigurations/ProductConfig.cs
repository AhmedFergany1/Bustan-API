using Bustan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Bustan.Infrastructure.EntityConfigurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id)
                .IsRequired()
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            builder.Property(p => p.ShortDescription)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnType("nvarchar(250)");

            builder.Property(p => p.Description)
                .IsRequired(false) //////
                .HasMaxLength(4000)     
                .HasColumnType("nvarchar(4000)");

            builder.Property(p => p.PurchasePrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.SellingPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.InStock)
                .IsRequired();

            builder.Property(p => p.SoldQuantity)
                .HasDefaultValue(0);

            builder.Property(p => p.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(p => p.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(p => p.AverageRating)
                .HasDefaultValue(0);

            builder.Property(p => p.ReviewsCount)
                .HasDefaultValue(0);

            builder.Property(p => p.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(p => p.CategoryId)
                .IsRequired() ///////
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.Property(p => p.SupplierId)
                .IsRequired() /////
                .HasMaxLength(36)
                .HasColumnType("nvarchar(36)");

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Images)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.OrderItems)
                .WithOne(oi => oi.Product)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.CartItems)
                .WithOne(ci => ci.Product)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.WishlistProducts)
                .WithOne(wp => wp.Product)
                .HasForeignKey(wp => wp.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Reviews)
                .WithOne(r => r.Product)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.OfferProducts)
                .WithOne(op => op.Product)
                .HasForeignKey(op => op.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => p.CategoryId)
                .HasDatabaseName("IX_Products_CategoryId");

            builder.HasIndex(p => p.SupplierId)
                .HasDatabaseName("IX_Products_SupplierId");

            builder.HasIndex(p => p.CreatedAt)
                .HasDatabaseName("IX_Products_CreatedAt");

            builder.HasIndex(p => new { p.CategoryId, p.InStock, p.SellingPrice })
                .HasDatabaseName("IX_Products_Category_InStock_Price");

            builder.HasIndex(p => new { p.CategoryId, p.AverageRating, p.ReviewsCount })
                .HasDatabaseName("IX_Products_Category_Rating");

            builder.HasIndex(p => p.SellingPrice)
                .HasDatabaseName("IX_Products_SellingPrice");

            builder.HasIndex(p => p.Name)
                .HasDatabaseName("IX_Products_Name");

            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
