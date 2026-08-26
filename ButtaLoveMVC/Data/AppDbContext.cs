using ButtaLoveMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ButtaLoveMVC.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
    {
        public DbSet<AppPage> AppPages { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<ContentBlock> ContentBlocks { get; set; }
        public DbSet<NewsletterSubscription> NewsletterSubscriptions { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<WishListItem> WishListItems { get; set; }
        public DbSet<WeightPrice> WeightPrices { get; set; }
        public DbSet<Fragrance> Fragrances { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // temp fix for pages and contentblocks constraint errors
            // Break the multiple cascade path for ContentBlocks
            builder.Entity<ContentBlock>()
                .HasOne(cb => cb.Author)
                .WithMany(u => u.AuthoredBlocks)
                .HasForeignKey(cb => cb.AuthorId)
                .OnDelete(DeleteBehavior.Restrict); // Change from Cascade to Restrict

            // Optional: Do the same for AppPage if you get a similar error there
            builder.Entity<AppPage>()
                .HasOne(p => p.Author)
                .WithMany(u => u.AuthoredPages)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // temp fix for orders and orderitem constraint errors
            // Break the multiple cascade path for Orders/OrderItems
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Seeding data ---
            var products = new List<Product>();
            var productImages = new List<ProductImage>();
            var imageIdCounter = 1;

            string[] categories = [
                "Bath Bomb", "Bath Salt", "Body Butta", "Body Lotion", "Body Milk",
                "Body Oil", "Body Scrub", "Body Soak", "Soap", "Truffle"
            ];

            string[] placeholders = [
                "/images/Products/Placeholders/comingsoonplaceholder.jpg",
                "/images/Products/Placeholders/lotionplaceholder.jpg",
                "/images/Products/Placeholders/placeholderlaptop.jpg",
                "/images/Products/Placeholders/saltsplaceholder.jpg",
                "/images/Products/Placeholders/soapplaceholder.jpg"
            ];

            // 1. Initialize the list and counter for each product's list of WeightPrices
            var weightPrices = new List<WeightPrice>();
            var wpIdCounter = 1;

            for (var catId = 1; catId <= categories.Length; catId++)
            {
                var catName = categories[catId - 1];

                for (var p = 1; p <= 5; p++)
                {
                    var productId = ((catId - 1) * 5) + p;

                    // Seed Product
                    products.Add(new Product
                    {
                        Id = productId,
                        Name = $"{catName} Variant {p}",
                        Slug = $"/products/{catName} Variant {p}",
                        Directions = "Please use with caution.",
                        Season = (p == 1) ? "Spring &#x1F33C; Fever" :
                            (p == 2) ? "Sweet &#x2600; Summertime" :
                            (p == 3) ? "Fall &#x1F341; Foliage" : "Wintergreen U+F56E Warmth",
                        Ingredients = "Chicken, Bacon, Ranch",
                        Disclaimer = "Don't rock the jukebox",
                        Description = $"Handcrafted {catName} for the ButtaLoveMVC collection. Perfect for your daily self-care routine.",
                        MetaDescription = $"Handcrafted {catName} for the ButtaLoveMVC collection. Perfect for your daily self-care routine.",
                        CategoryId = catId
                    });

                    // 2. Seed 5 Weight/Price options for this specific product
                    for (var w = 1; w <= 5; w++)
                    {
                        var oz = w * 4; // Generates 4oz, 8oz, 12oz, 16oz, 20oz
                        weightPrices.Add(new WeightPrice
                        {
                            Id = wpIdCounter++,
                            ProductId = productId,
                            Weight = oz,
                            // Incremental pricing: USD 15.00, USD 20.00, USD 25.00, etc.
                            Price = (decimal)(10.00 + (w * 5.00))
                        });
                    }

                    // Seed 5 Images for each Product using the placeholders
                    for (var i = 0; i < placeholders.Length; i++)
                    {
                        productImages.Add(new ProductImage
                        {
                            Id = imageIdCounter++,
                            ProductId = productId,
                            Url = placeholders[i],
                            IsMain = i == 1
                        });
                    }
                }
            }

            //Categories come first
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Bath Bomb", Type = CategoryType.Product },
                new Category { Id = 2, Name = "Bath Salt", Type = CategoryType.Product },
                new Category { Id = 3, Name = "Body Butta", Type = CategoryType.Product },
                new Category { Id = 4, Name = "Body Lotion", Type = CategoryType.Product },
                new Category { Id = 5, Name = "Body Milk", Type = CategoryType.Product },
                new Category { Id = 6, Name = "Body Oil", Type = CategoryType.Product },
                new Category { Id = 7, Name = "Body Scrub", Type = CategoryType.Product },
                new Category { Id = 8, Name = "Body Soak", Type = CategoryType.Product },
                new Category { Id = 9, Name = "Soap", Type = CategoryType.Product },
                new Category { Id = 10, Name = "Truffle", Type = CategoryType.Product }
            );
            //Products second (parents)
            builder.Entity<Product>().HasData(products);
            //Seed product WeightPrices last(Children)... These depend on product IDs
            builder.Entity<WeightPrice>().HasData(weightPrices);
            builder.Entity<ProductImage>().HasData(productImages);
        }
    }
}