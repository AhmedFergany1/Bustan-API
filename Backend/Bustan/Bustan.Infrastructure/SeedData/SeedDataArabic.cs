using Bustan.Domain.Entities;
using Bustan.Domain.Enum;
using Bustan.Infrastructure.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace Bustan.Infrastructure.SeedData
{
    public static class SeedDataArabic
    {
        public static class Ids
        {
            public const string AdminUser = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";
            public const string User1 = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb";
            public const string User2 = "cccccccc-cccc-cccc-cccc-cccccccccccc";
            public const string User3 = "dddddddd-dddd-dddd-dddd-dddddddddddd";

            public const string CategoryPhones = "cat-0001-0000-0000-000000000001";
            public const string CategoryLaptops = "cat-0002-0000-0000-000000000002";

            public const string Supplier1 = "sup-0001-0000-0000-000000000001";
            public const string Supplier2 = "sup-0002-0000-0000-000000000002";

            public const string Product1 = "prd-0001-0000-0000-000000000001";
            public const string Product2 = "prd-0002-0000-0000-000000000002";
            public const string Product3 = "prd-0003-0000-0000-000000000003";

            public const string OfferActive = "off-0001-0000-0000-000000000001";
            public const string OfferExpired = "off-0002-0000-0000-000000000002";

            public const string CartAdmin = "cart-admin-000000000001";
            public const string WishlistAdmin = "wish-admin-000000000001";

            public const string OrderAdmin = "ord-admin-000000000001";
        }

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var db = services.GetRequiredService<BustanDbContext>();

            // نفّذ الميجريشنز
            await db.Database.MigrateAsync();

            var roles = new[] { "Admin", "User" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                {
                    var createRole = await roleManager.CreateAsync(new IdentityRole(r));
                    if (!createRole.Succeeded)
                    {
                        throw new Exception($"فشل إنشاء الدور {r}: {string.Join(", ", createRole.Errors.Select(e => e.Description))}");
                    }
                }
            }

            async Task<AppUser> EnsureUserAsync(string id, string userName, string email, string password, string role)
            {
                var user = await db.AppUsers
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(u => u.Id == id || u.Email == email);

                if (user != null)
                {
                    if (user.IsDeleted)
                    {
                        user.IsDeleted = false;
                        db.AppUsers.Update(user);
                        await db.SaveChangesAsync();
                    }

                    if (!await userManager.IsInRoleAsync(user, role))
                        await userManager.AddToRoleAsync(user, role);

                    return user;
                }

                user = new AppUser
                {
                    Id = id,
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    FName = userName + "الاسم",
                    LName = "لقب",
                    City = "القاهرة",
                    CreatedAt = DateTime.UtcNow,
                    IsBlocked = false
                };

                var res = await userManager.CreateAsync(user, password);
                if (!res.Succeeded)
                    throw new Exception($"فشل إنشاء المستخدم {userName}: {string.Join(", ", res.Errors.Select(e => e.Description))}");

                // ضع الدور
                var addRole = await userManager.AddToRoleAsync(user, role);
                if (!addRole.Succeeded)
                    throw new Exception($"فشل إضافة الدور للمستخدم {userName}: {string.Join(", ", addRole.Errors.Select(e => e.Description))}");

                return user;
            }

            // أنشئ حساب Admin واحد فقط
            var admin = await userManager.FindByIdAsync(Ids.AdminUser);
            if (admin == null)
            {
                admin = new AppUser
                {
                    Id = Ids.AdminUser,
                    UserName = "admin",
                    Email = "admin@example.com",
                    EmailConfirmed = true,
                    FName = "مدير",
                    LName = "الموقع",
                    City = "القاهرة",
                    CreatedAt = DateTime.UtcNow,
                    IsBlocked = false
                };

                var createAdmin = await userManager.CreateAsync(admin, "P@ssw0rd!");
                if (!createAdmin.Succeeded)
                    throw new Exception($"فشل إنشاء المشرف: {string.Join(", ", createAdmin.Errors.Select(e => e.Description))}");

                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // أنشئ بقية الحسابات كـ User
            var u1 = await EnsureUserAsync(Ids.User1, "mohamed", "mohamed@example.com", "P@ssw0rd!", "User");
            var u2 = await EnsureUserAsync(Ids.User2, "sara", "sara@example.com", "P@ssw0rd!", "User");
            var u3 = await EnsureUserAsync(Ids.User3, "ahmed", "ahmed@example.com", "P@ssw0rd!", "User");

            // ---------- بيانات عربية: Categories ----------
            if (!await db.Categories.AnyAsync())
            {
                var categories = new[]
                {
                new Category { Id = Ids.CategoryPhones, Name = "هواتف", ImageUrl = "/images/categories/phones-ar.jpg", CreatedAt = DateTime.UtcNow },
                new Category { Id = Ids.CategoryLaptops, Name = "حاسبات محمولة", ImageUrl = "/images/categories/laptops-ar.jpg", CreatedAt = DateTime.UtcNow }
            };
                db.Categories.AddRange(categories);
                await db.SaveChangesAsync();
            }

            // ---------- موردين Suppliers بالعربي ----------
            if (!await db.Suppliers.AnyAsync())
            {
                var suppliers = new[]
                {
                new Supplier { Id = Ids.Supplier1, Name = "المورد الأول", PhoneNumber = "+201234567890", Address = "مدينة نصر", Email = "supplier1@arabic.com", Notes = "يوفر هواتف ذكية" },
                new Supplier { Id = Ids.Supplier2, Name = "المورد الثاني", PhoneNumber = "+201098765432", Address = "المعادي", Email = "supplier2@arabic.com", Notes = "يورد حواسيب" }
            };
                db.Suppliers.AddRange(suppliers);
                await db.SaveChangesAsync();
            }

            // ---------- المنتجات Products بالعربي ----------
            if (!await db.Products.AnyAsync())
            {
                var products = new[]
                {
                new Product
                {
                    Id = Ids.Product1,
                    Name = "هاتف أ", // Phone A
                    ShortDescription = "هاتف ذكي بسعر مناسب",
                    Description = "هاتف أ يأتي بمعالج قوي، كاميرا جيدة، وشاشة واضحة.",
                    PurchasePrice = 150m,
                    SellingPrice = 199.99m,
                    InStock = 12,
                    SoldQuantity = 3,
                    CreatedAt = DateTime.UtcNow,
                    CategoryId = Ids.CategoryPhones,
                    SupplierId = Ids.Supplier1,
                    AverageRating = 4.5,
                    ReviewsCount = 2
                },
                new Product
                {
                    Id = Ids.Product2,
                    Name = "هاتف ب (غير متوفر)",
                    ShortDescription = "هاتف بمواصفات متوسطة",
                    Description = "هاتف ب مثال لحالة المنتج غير المتوفر في المخزون.",
                    PurchasePrice = 100m,
                    SellingPrice = 129.50m,
                    InStock = 0,
                    SoldQuantity = 0,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    CategoryId = Ids.CategoryPhones,
                    SupplierId = Ids.Supplier2,
                    AverageRating = 0,
                    ReviewsCount = 0
                },
                new Product
                {
                    Id = Ids.Product3,
                    Name = "حاسب محمول أ",
                    ShortDescription = "حاسب محمول للأعمال",
                    Description = "حاسب محمول قوي للمطورين والعمل المكتبي.",
                    PurchasePrice = 700m,
                    SellingPrice = 899.00m,
                    InStock = 5,
                    SoldQuantity = 1,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    CategoryId = Ids.CategoryLaptops,
                    SupplierId = Ids.Supplier2,
                    AverageRating = 5,
                    ReviewsCount = 1
                }
            };

                db.Products.AddRange(products);
                await db.SaveChangesAsync();
            }

            // ---------- صور للمنتجات ProductImages بالعربي ----------
            if (!await db.ProductImages.AnyAsync())
            {
                var images = new[]
                {
                new ProductImage { ImageUrl = "/images/products/phone-a-1.jpg", IsPrimary = true, ProductId = Ids.Product1 },
                new ProductImage { ImageUrl = "/images/products/phone-a-2.jpg", IsPrimary = false, ProductId = Ids.Product1 },
                new ProductImage { ImageUrl = "/images/products/laptop-a-1.jpg", IsPrimary = true, ProductId = Ids.Product3 }
            };
                db.ProductImages.AddRange(images);
                await db.SaveChangesAsync();
            }

            // ---------- العروض Offers بالعربي ----------
            if (!await db.Offers.AnyAsync())
            {
                var offers = new[]
                {
                new Offer
                {
                    Id = Ids.OfferActive,
                    Title = "عرض الصيف - خصم 10٪ على الهواتف",
                    Description = "خصم لمدة محدودة على مجموعة مختارة من الهواتف.",
                    Discount = 10,
                    Type = OfferType.Category,
                    StartDate = DateTime.UtcNow.AddDays(-3),
                    EndDate = DateTime.UtcNow.AddDays(14),
                    CategoryId = Ids.CategoryPhones
                },
                new Offer
                {
                    Id = Ids.OfferExpired,
                    Title = "عرض قديم (منتهي)",
                    Description = "عرض انتهت صلاحيته",
                    Discount = 50,
                    Type = OfferType.General,
                    StartDate = DateTime.UtcNow.AddMonths(-2),
                    EndDate = DateTime.UtcNow.AddMonths(-1),
                    CategoryId = null
                }
            };
                db.Offers.AddRange(offers);
                await db.SaveChangesAsync();
            }

            // ---------- OfferProducts ربط العروض بالمنتجات ----------
            if (!await db.OfferProducts.AnyAsync())
            {
                db.OfferProducts.Add(new OfferProduct
                {
                    OfferId = Ids.OfferActive,
                    ProductId = Ids.Product1
                });
                await db.SaveChangesAsync();
            }

            // ---------- Carts & CartItems (مثال للمشرف Admin) ----------
            if (!await db.Carts.AnyAsync(c => c.AppUserId == Ids.AdminUser))
            {
                var cart = new Cart
                {
                    Id = Ids.CartAdmin,
                    AppUserId = Ids.AdminUser,
                    TotalPrice = 0m
                };

                var ci = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = Ids.Product1,
                    Quantity = 1,
                    UnitPrice = 199.99m,
                    SubTotal = Math.Round(199.99m * 1, 2)
                };

                db.Carts.Add(cart);
                db.CartItems.Add(ci);
                cart.TotalPrice = ci.SubTotal;
                await db.SaveChangesAsync();
            }

            // ---------- Wishlists & WishlistProducts (Admin example) ----------
            if (!await db.Wishlists.AnyAsync(w => w.AppUserId == Ids.AdminUser))
            {
                var wl = new Wishlist { Id = Ids.WishlistAdmin, AppUserId = Ids.AdminUser };
                db.Wishlists.Add(wl);
                await db.SaveChangesAsync();

                db.WishlistProducts.Add(new WishlistProduct
                {
                    WishlistId = wl.Id,
                    ProductId = Ids.Product3
                });
                await db.SaveChangesAsync();
            }

            // ---------- Orders & OrderItems (Admin example) ----------
            if (!await db.Orders.AnyAsync(o => o.Id == Ids.OrderAdmin))
            {
                var order = new Order
                {
                    Id = Ids.OrderAdmin,
                    AppUserId = Ids.AdminUser,
                    OrderDate = DateTime.UtcNow,
                    Address = "شارع النيل، القاهرة",
                    PhoneNumber = "+201111111111",
                    DeliveryFee = 15m,
                    Status = OrderStatus.Pending
                };

                var oi = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = Ids.Product1,
                    Quantity = 1,
                    UnitPrice = 199.99m,
                    Discount = 10m
                };

                oi.SubTotal = Math.Round(oi.UnitPrice * oi.Quantity, 2);
                oi.DiscountAmount = Math.Round(oi.SubTotal * oi.Discount / 100m, 2);
                oi.FinalUnitPrice = Math.Round((oi.SubTotal - oi.DiscountAmount) / oi.Quantity, 2);
                oi.FinalSubTotal = Math.Round(oi.FinalUnitPrice * oi.Quantity, 2);

                order.TotalOrder = oi.FinalSubTotal;
                order.FinalOrder = Math.Round(order.TotalOrder + order.DeliveryFee, 2);

                db.Orders.Add(order);
                db.OrderItems.Add(oi);
                await db.SaveChangesAsync();
            }

            // ---------- Reviews بالعربي ----------
            if (!await db.Reviews.AnyAsync(r => r.ProductId == Ids.Product1))
            {
                db.Reviews.Add(new Review
                {
                    ProductId = Ids.Product1,
                    AppUserId = Ids.User1,
                    Rating = 5,
                    Comment = "ممتاز جداً، أنصح به."
                });

                db.Reviews.Add(new Review
                {
                    ProductId = Ids.Product1,
                    AppUserId = Ids.User2,
                    Rating = 4,
                    Comment = "جيد مقابل السعر."
                });

                await db.SaveChangesAsync();

                // أعد حساب متوسط التقييم والعدد
                var prod = await db.Products.FindAsync(Ids.Product1);
                if (prod != null)
                {
                    var reviews = await db.Reviews.Where(r => r.ProductId == prod.Id).ToListAsync();
                    prod.ReviewsCount = reviews.Count;
                    prod.AverageRating = reviews.Count == 0 ? 0 : Math.Round(reviews.Average(r => r.Rating), 2);
                    db.Products.Update(prod);
                    await db.SaveChangesAsync();
                }
            }

            // ---------- نهاية الـ seeding ----------
        }
    }
}
