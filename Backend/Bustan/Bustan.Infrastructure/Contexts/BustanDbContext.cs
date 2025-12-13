using Bustan.Domain.Entities;
using Bustan.Infrastructure.EntityConfigurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bustan.Infrastructure.Contexts
{
    public class BustanDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistProduct> WishlistProducts { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<OfferProduct> OfferProducts { get; set; }
        public DbSet<UserHistory> UserHistories { get; set; }
        public DbSet<AdminHistory> AdminHistories { get; set; }
        public DbSet<RagCollection> RagCollections { get; set; }
        public DbSet<RagCollectionFile> RagCollectionFiles { get; set; }

        public BustanDbContext(DbContextOptions<BustanDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
       
            builder.ApplyConfigurationsFromAssembly(typeof(AppUserConfig).Assembly);
        }
    }
}