using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ButtaLoveMVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BirthMonth = table.Column<int>(type: "int", nullable: false),
                    BirthDay = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fragrances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Season = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fragrances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsletterSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsletterSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MetaDescription = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    MetaKeywords = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPages_AspNetUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShippingCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StripePaymentIntentId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OrderStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrackingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Carrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShippingRecipient = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ShippingCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShippingState = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShippingZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PromoCodeUsed = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Directions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ingredients = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Disclaimer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Season = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MetaDescription = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    IsDiscontinued = table.Column<bool>(type: "bit", nullable: false),
                    HideIfOutOfStock = table.Column<bool>(type: "bit", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    FragranceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Fragrances_FragranceId",
                        column: x => x.FragranceId,
                        principalTable: "Fragrances",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ContentBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HtmlContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CSSClassName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderOnPage = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    AppPageId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentBlocks_AppPages_AppPageId",
                        column: x => x.AppPageId,
                        principalTable: "AppPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContentBlocks_AspNetUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContentBlocks_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Fragrance = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    PriceAtPurchase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    IsMain = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WeightPrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeightPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeightPrices_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WishListItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishListItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WishListItems_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WishListItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "Bath Bomb", 2 },
                    { 2, "Bath Salt", 2 },
                    { 3, "Body Butta", 2 },
                    { 4, "Body Lotion", 2 },
                    { 5, "Body Milk", 2 },
                    { 6, "Body Oil", 2 },
                    { 7, "Body Scrub", 2 },
                    { 8, "Body Soak", 2 },
                    { 9, "Soap", 2 },
                    { 10, "Truffle", 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Directions", "Disclaimer", "FragranceId", "HideIfOutOfStock", "Ingredients", "IsDiscontinued", "MetaDescription", "Name", "Season", "Slug", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Bomb Variant 1", "Spring &#x1F33C; Fever", "/products/Bath Bomb Variant 1", 0 },
                    { 2, 1, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Bomb Variant 2", "Sweet &#x2600; Summertime", "/products/Bath Bomb Variant 2", 0 },
                    { 3, 1, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Bomb Variant 3", "Fall &#x1F341; Foliage", "/products/Bath Bomb Variant 3", 0 },
                    { 4, 1, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Bomb Variant 4", "Wintergreen U+F56E Warmth", "/products/Bath Bomb Variant 4", 0 },
                    { 5, 1, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Bomb for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Bomb Variant 5", "Wintergreen U+F56E Warmth", "/products/Bath Bomb Variant 5", 0 },
                    { 6, 2, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Salt Variant 1", "Spring &#x1F33C; Fever", "/products/Bath Salt Variant 1", 0 },
                    { 7, 2, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Salt Variant 2", "Sweet &#x2600; Summertime", "/products/Bath Salt Variant 2", 0 },
                    { 8, 2, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Salt Variant 3", "Fall &#x1F341; Foliage", "/products/Bath Salt Variant 3", 0 },
                    { 9, 2, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Salt Variant 4", "Wintergreen U+F56E Warmth", "/products/Bath Salt Variant 4", 0 },
                    { 10, 2, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Bath Salt for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Bath Salt Variant 5", "Wintergreen U+F56E Warmth", "/products/Bath Salt Variant 5", 0 },
                    { 11, 3, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Butta Variant 1", "Spring &#x1F33C; Fever", "/products/Body Butta Variant 1", 0 },
                    { 12, 3, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Butta Variant 2", "Sweet &#x2600; Summertime", "/products/Body Butta Variant 2", 0 },
                    { 13, 3, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Butta Variant 3", "Fall &#x1F341; Foliage", "/products/Body Butta Variant 3", 0 },
                    { 14, 3, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Butta Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Butta Variant 4", 0 },
                    { 15, 3, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Butta for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Butta Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Butta Variant 5", 0 },
                    { 16, 4, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Lotion Variant 1", "Spring &#x1F33C; Fever", "/products/Body Lotion Variant 1", 0 },
                    { 17, 4, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Lotion Variant 2", "Sweet &#x2600; Summertime", "/products/Body Lotion Variant 2", 0 },
                    { 18, 4, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Lotion Variant 3", "Fall &#x1F341; Foliage", "/products/Body Lotion Variant 3", 0 },
                    { 19, 4, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Lotion Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Lotion Variant 4", 0 },
                    { 20, 4, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Lotion for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Lotion Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Lotion Variant 5", 0 },
                    { 21, 5, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Milk Variant 1", "Spring &#x1F33C; Fever", "/products/Body Milk Variant 1", 0 },
                    { 22, 5, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Milk Variant 2", "Sweet &#x2600; Summertime", "/products/Body Milk Variant 2", 0 },
                    { 23, 5, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Milk Variant 3", "Fall &#x1F341; Foliage", "/products/Body Milk Variant 3", 0 },
                    { 24, 5, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Milk Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Milk Variant 4", 0 },
                    { 25, 5, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Milk for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Milk Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Milk Variant 5", 0 },
                    { 26, 6, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Oil Variant 1", "Spring &#x1F33C; Fever", "/products/Body Oil Variant 1", 0 },
                    { 27, 6, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Oil Variant 2", "Sweet &#x2600; Summertime", "/products/Body Oil Variant 2", 0 },
                    { 28, 6, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Oil Variant 3", "Fall &#x1F341; Foliage", "/products/Body Oil Variant 3", 0 },
                    { 29, 6, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Oil Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Oil Variant 4", 0 },
                    { 30, 6, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Oil for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Oil Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Oil Variant 5", 0 },
                    { 31, 7, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Scrub Variant 1", "Spring &#x1F33C; Fever", "/products/Body Scrub Variant 1", 0 },
                    { 32, 7, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Scrub Variant 2", "Sweet &#x2600; Summertime", "/products/Body Scrub Variant 2", 0 },
                    { 33, 7, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Scrub Variant 3", "Fall &#x1F341; Foliage", "/products/Body Scrub Variant 3", 0 },
                    { 34, 7, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Scrub Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Scrub Variant 4", 0 },
                    { 35, 7, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Scrub for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Scrub Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Scrub Variant 5", 0 },
                    { 36, 8, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Soak Variant 1", "Spring &#x1F33C; Fever", "/products/Body Soak Variant 1", 0 },
                    { 37, 8, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Soak Variant 2", "Sweet &#x2600; Summertime", "/products/Body Soak Variant 2", 0 },
                    { 38, 8, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Soak Variant 3", "Fall &#x1F341; Foliage", "/products/Body Soak Variant 3", 0 },
                    { 39, 8, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Soak Variant 4", "Wintergreen U+F56E Warmth", "/products/Body Soak Variant 4", 0 },
                    { 40, 8, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Body Soak for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Body Soak Variant 5", "Wintergreen U+F56E Warmth", "/products/Body Soak Variant 5", 0 },
                    { 41, 9, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Soap Variant 1", "Spring &#x1F33C; Fever", "/products/Soap Variant 1", 0 },
                    { 42, 9, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Soap Variant 2", "Sweet &#x2600; Summertime", "/products/Soap Variant 2", 0 },
                    { 43, 9, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Soap Variant 3", "Fall &#x1F341; Foliage", "/products/Soap Variant 3", 0 },
                    { 44, 9, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Soap Variant 4", "Wintergreen U+F56E Warmth", "/products/Soap Variant 4", 0 },
                    { 45, 9, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Soap for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Soap Variant 5", "Wintergreen U+F56E Warmth", "/products/Soap Variant 5", 0 },
                    { 46, 10, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Truffle Variant 1", "Spring &#x1F33C; Fever", "/products/Truffle Variant 1", 0 },
                    { 47, 10, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Truffle Variant 2", "Sweet &#x2600; Summertime", "/products/Truffle Variant 2", 0 },
                    { 48, 10, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Truffle Variant 3", "Fall &#x1F341; Foliage", "/products/Truffle Variant 3", 0 },
                    { 49, 10, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Truffle Variant 4", "Wintergreen U+F56E Warmth", "/products/Truffle Variant 4", 0 },
                    { 50, 10, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Please use with caution.", "Don't rock the jukebox", null, false, "Chicken, Bacon, Ranch", false, "Handcrafted Truffle for the ButtaLoveMVC collection. Perfect for your daily self-care routine.", "Truffle Variant 5", "Wintergreen U+F56E Warmth", "/products/Truffle Variant 5", 0 }
                });

            migrationBuilder.InsertData(
                table: "ProductImages",
                columns: new[] { "Id", "IsMain", "ProductId", "Url" },
                values: new object[,]
                {
                    { 1, false, 1, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 2, true, 1, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 3, false, 1, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 4, false, 1, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 5, false, 1, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 6, false, 2, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 7, true, 2, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 8, false, 2, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 9, false, 2, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 10, false, 2, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 11, false, 3, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 12, true, 3, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 13, false, 3, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 14, false, 3, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 15, false, 3, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 16, false, 4, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 17, true, 4, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 18, false, 4, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 19, false, 4, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 20, false, 4, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 21, false, 5, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 22, true, 5, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 23, false, 5, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 24, false, 5, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 25, false, 5, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 26, false, 6, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 27, true, 6, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 28, false, 6, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 29, false, 6, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 30, false, 6, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 31, false, 7, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 32, true, 7, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 33, false, 7, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 34, false, 7, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 35, false, 7, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 36, false, 8, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 37, true, 8, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 38, false, 8, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 39, false, 8, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 40, false, 8, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 41, false, 9, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 42, true, 9, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 43, false, 9, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 44, false, 9, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 45, false, 9, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 46, false, 10, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 47, true, 10, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 48, false, 10, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 49, false, 10, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 50, false, 10, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 51, false, 11, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 52, true, 11, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 53, false, 11, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 54, false, 11, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 55, false, 11, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 56, false, 12, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 57, true, 12, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 58, false, 12, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 59, false, 12, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 60, false, 12, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 61, false, 13, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 62, true, 13, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 63, false, 13, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 64, false, 13, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 65, false, 13, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 66, false, 14, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 67, true, 14, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 68, false, 14, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 69, false, 14, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 70, false, 14, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 71, false, 15, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 72, true, 15, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 73, false, 15, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 74, false, 15, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 75, false, 15, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 76, false, 16, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 77, true, 16, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 78, false, 16, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 79, false, 16, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 80, false, 16, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 81, false, 17, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 82, true, 17, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 83, false, 17, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 84, false, 17, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 85, false, 17, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 86, false, 18, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 87, true, 18, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 88, false, 18, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 89, false, 18, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 90, false, 18, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 91, false, 19, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 92, true, 19, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 93, false, 19, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 94, false, 19, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 95, false, 19, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 96, false, 20, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 97, true, 20, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 98, false, 20, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 99, false, 20, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 100, false, 20, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 101, false, 21, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 102, true, 21, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 103, false, 21, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 104, false, 21, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 105, false, 21, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 106, false, 22, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 107, true, 22, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 108, false, 22, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 109, false, 22, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 110, false, 22, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 111, false, 23, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 112, true, 23, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 113, false, 23, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 114, false, 23, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 115, false, 23, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 116, false, 24, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 117, true, 24, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 118, false, 24, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 119, false, 24, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 120, false, 24, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 121, false, 25, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 122, true, 25, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 123, false, 25, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 124, false, 25, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 125, false, 25, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 126, false, 26, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 127, true, 26, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 128, false, 26, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 129, false, 26, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 130, false, 26, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 131, false, 27, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 132, true, 27, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 133, false, 27, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 134, false, 27, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 135, false, 27, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 136, false, 28, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 137, true, 28, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 138, false, 28, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 139, false, 28, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 140, false, 28, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 141, false, 29, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 142, true, 29, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 143, false, 29, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 144, false, 29, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 145, false, 29, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 146, false, 30, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 147, true, 30, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 148, false, 30, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 149, false, 30, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 150, false, 30, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 151, false, 31, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 152, true, 31, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 153, false, 31, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 154, false, 31, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 155, false, 31, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 156, false, 32, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 157, true, 32, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 158, false, 32, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 159, false, 32, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 160, false, 32, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 161, false, 33, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 162, true, 33, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 163, false, 33, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 164, false, 33, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 165, false, 33, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 166, false, 34, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 167, true, 34, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 168, false, 34, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 169, false, 34, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 170, false, 34, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 171, false, 35, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 172, true, 35, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 173, false, 35, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 174, false, 35, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 175, false, 35, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 176, false, 36, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 177, true, 36, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 178, false, 36, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 179, false, 36, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 180, false, 36, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 181, false, 37, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 182, true, 37, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 183, false, 37, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 184, false, 37, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 185, false, 37, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 186, false, 38, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 187, true, 38, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 188, false, 38, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 189, false, 38, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 190, false, 38, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 191, false, 39, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 192, true, 39, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 193, false, 39, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 194, false, 39, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 195, false, 39, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 196, false, 40, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 197, true, 40, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 198, false, 40, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 199, false, 40, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 200, false, 40, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 201, false, 41, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 202, true, 41, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 203, false, 41, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 204, false, 41, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 205, false, 41, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 206, false, 42, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 207, true, 42, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 208, false, 42, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 209, false, 42, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 210, false, 42, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 211, false, 43, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 212, true, 43, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 213, false, 43, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 214, false, 43, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 215, false, 43, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 216, false, 44, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 217, true, 44, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 218, false, 44, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 219, false, 44, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 220, false, 44, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 221, false, 45, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 222, true, 45, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 223, false, 45, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 224, false, 45, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 225, false, 45, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 226, false, 46, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 227, true, 46, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 228, false, 46, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 229, false, 46, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 230, false, 46, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 231, false, 47, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 232, true, 47, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 233, false, 47, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 234, false, 47, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 235, false, 47, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 236, false, 48, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 237, true, 48, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 238, false, 48, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 239, false, 48, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 240, false, 48, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 241, false, 49, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 242, true, 49, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 243, false, 49, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 244, false, 49, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 245, false, 49, "/images/Products/Placeholders/soapplaceholder.jpg" },
                    { 246, false, 50, "/images/Products/Placeholders/comingsoonplaceholder.jpg" },
                    { 247, true, 50, "/images/Products/Placeholders/lotionplaceholder.jpg" },
                    { 248, false, 50, "/images/Products/Placeholders/placeholderlaptop.jpg" },
                    { 249, false, 50, "/images/Products/Placeholders/saltsplaceholder.jpg" },
                    { 250, false, 50, "/images/Products/Placeholders/soapplaceholder.jpg" }
                });

            migrationBuilder.InsertData(
                table: "WeightPrices",
                columns: new[] { "Id", "Price", "ProductId", "Weight" },
                values: new object[,]
                {
                    { 1, 15m, 1, 4.0 },
                    { 2, 20m, 1, 8.0 },
                    { 3, 25m, 1, 12.0 },
                    { 4, 30m, 1, 16.0 },
                    { 5, 35m, 1, 20.0 },
                    { 6, 15m, 2, 4.0 },
                    { 7, 20m, 2, 8.0 },
                    { 8, 25m, 2, 12.0 },
                    { 9, 30m, 2, 16.0 },
                    { 10, 35m, 2, 20.0 },
                    { 11, 15m, 3, 4.0 },
                    { 12, 20m, 3, 8.0 },
                    { 13, 25m, 3, 12.0 },
                    { 14, 30m, 3, 16.0 },
                    { 15, 35m, 3, 20.0 },
                    { 16, 15m, 4, 4.0 },
                    { 17, 20m, 4, 8.0 },
                    { 18, 25m, 4, 12.0 },
                    { 19, 30m, 4, 16.0 },
                    { 20, 35m, 4, 20.0 },
                    { 21, 15m, 5, 4.0 },
                    { 22, 20m, 5, 8.0 },
                    { 23, 25m, 5, 12.0 },
                    { 24, 30m, 5, 16.0 },
                    { 25, 35m, 5, 20.0 },
                    { 26, 15m, 6, 4.0 },
                    { 27, 20m, 6, 8.0 },
                    { 28, 25m, 6, 12.0 },
                    { 29, 30m, 6, 16.0 },
                    { 30, 35m, 6, 20.0 },
                    { 31, 15m, 7, 4.0 },
                    { 32, 20m, 7, 8.0 },
                    { 33, 25m, 7, 12.0 },
                    { 34, 30m, 7, 16.0 },
                    { 35, 35m, 7, 20.0 },
                    { 36, 15m, 8, 4.0 },
                    { 37, 20m, 8, 8.0 },
                    { 38, 25m, 8, 12.0 },
                    { 39, 30m, 8, 16.0 },
                    { 40, 35m, 8, 20.0 },
                    { 41, 15m, 9, 4.0 },
                    { 42, 20m, 9, 8.0 },
                    { 43, 25m, 9, 12.0 },
                    { 44, 30m, 9, 16.0 },
                    { 45, 35m, 9, 20.0 },
                    { 46, 15m, 10, 4.0 },
                    { 47, 20m, 10, 8.0 },
                    { 48, 25m, 10, 12.0 },
                    { 49, 30m, 10, 16.0 },
                    { 50, 35m, 10, 20.0 },
                    { 51, 15m, 11, 4.0 },
                    { 52, 20m, 11, 8.0 },
                    { 53, 25m, 11, 12.0 },
                    { 54, 30m, 11, 16.0 },
                    { 55, 35m, 11, 20.0 },
                    { 56, 15m, 12, 4.0 },
                    { 57, 20m, 12, 8.0 },
                    { 58, 25m, 12, 12.0 },
                    { 59, 30m, 12, 16.0 },
                    { 60, 35m, 12, 20.0 },
                    { 61, 15m, 13, 4.0 },
                    { 62, 20m, 13, 8.0 },
                    { 63, 25m, 13, 12.0 },
                    { 64, 30m, 13, 16.0 },
                    { 65, 35m, 13, 20.0 },
                    { 66, 15m, 14, 4.0 },
                    { 67, 20m, 14, 8.0 },
                    { 68, 25m, 14, 12.0 },
                    { 69, 30m, 14, 16.0 },
                    { 70, 35m, 14, 20.0 },
                    { 71, 15m, 15, 4.0 },
                    { 72, 20m, 15, 8.0 },
                    { 73, 25m, 15, 12.0 },
                    { 74, 30m, 15, 16.0 },
                    { 75, 35m, 15, 20.0 },
                    { 76, 15m, 16, 4.0 },
                    { 77, 20m, 16, 8.0 },
                    { 78, 25m, 16, 12.0 },
                    { 79, 30m, 16, 16.0 },
                    { 80, 35m, 16, 20.0 },
                    { 81, 15m, 17, 4.0 },
                    { 82, 20m, 17, 8.0 },
                    { 83, 25m, 17, 12.0 },
                    { 84, 30m, 17, 16.0 },
                    { 85, 35m, 17, 20.0 },
                    { 86, 15m, 18, 4.0 },
                    { 87, 20m, 18, 8.0 },
                    { 88, 25m, 18, 12.0 },
                    { 89, 30m, 18, 16.0 },
                    { 90, 35m, 18, 20.0 },
                    { 91, 15m, 19, 4.0 },
                    { 92, 20m, 19, 8.0 },
                    { 93, 25m, 19, 12.0 },
                    { 94, 30m, 19, 16.0 },
                    { 95, 35m, 19, 20.0 },
                    { 96, 15m, 20, 4.0 },
                    { 97, 20m, 20, 8.0 },
                    { 98, 25m, 20, 12.0 },
                    { 99, 30m, 20, 16.0 },
                    { 100, 35m, 20, 20.0 },
                    { 101, 15m, 21, 4.0 },
                    { 102, 20m, 21, 8.0 },
                    { 103, 25m, 21, 12.0 },
                    { 104, 30m, 21, 16.0 },
                    { 105, 35m, 21, 20.0 },
                    { 106, 15m, 22, 4.0 },
                    { 107, 20m, 22, 8.0 },
                    { 108, 25m, 22, 12.0 },
                    { 109, 30m, 22, 16.0 },
                    { 110, 35m, 22, 20.0 },
                    { 111, 15m, 23, 4.0 },
                    { 112, 20m, 23, 8.0 },
                    { 113, 25m, 23, 12.0 },
                    { 114, 30m, 23, 16.0 },
                    { 115, 35m, 23, 20.0 },
                    { 116, 15m, 24, 4.0 },
                    { 117, 20m, 24, 8.0 },
                    { 118, 25m, 24, 12.0 },
                    { 119, 30m, 24, 16.0 },
                    { 120, 35m, 24, 20.0 },
                    { 121, 15m, 25, 4.0 },
                    { 122, 20m, 25, 8.0 },
                    { 123, 25m, 25, 12.0 },
                    { 124, 30m, 25, 16.0 },
                    { 125, 35m, 25, 20.0 },
                    { 126, 15m, 26, 4.0 },
                    { 127, 20m, 26, 8.0 },
                    { 128, 25m, 26, 12.0 },
                    { 129, 30m, 26, 16.0 },
                    { 130, 35m, 26, 20.0 },
                    { 131, 15m, 27, 4.0 },
                    { 132, 20m, 27, 8.0 },
                    { 133, 25m, 27, 12.0 },
                    { 134, 30m, 27, 16.0 },
                    { 135, 35m, 27, 20.0 },
                    { 136, 15m, 28, 4.0 },
                    { 137, 20m, 28, 8.0 },
                    { 138, 25m, 28, 12.0 },
                    { 139, 30m, 28, 16.0 },
                    { 140, 35m, 28, 20.0 },
                    { 141, 15m, 29, 4.0 },
                    { 142, 20m, 29, 8.0 },
                    { 143, 25m, 29, 12.0 },
                    { 144, 30m, 29, 16.0 },
                    { 145, 35m, 29, 20.0 },
                    { 146, 15m, 30, 4.0 },
                    { 147, 20m, 30, 8.0 },
                    { 148, 25m, 30, 12.0 },
                    { 149, 30m, 30, 16.0 },
                    { 150, 35m, 30, 20.0 },
                    { 151, 15m, 31, 4.0 },
                    { 152, 20m, 31, 8.0 },
                    { 153, 25m, 31, 12.0 },
                    { 154, 30m, 31, 16.0 },
                    { 155, 35m, 31, 20.0 },
                    { 156, 15m, 32, 4.0 },
                    { 157, 20m, 32, 8.0 },
                    { 158, 25m, 32, 12.0 },
                    { 159, 30m, 32, 16.0 },
                    { 160, 35m, 32, 20.0 },
                    { 161, 15m, 33, 4.0 },
                    { 162, 20m, 33, 8.0 },
                    { 163, 25m, 33, 12.0 },
                    { 164, 30m, 33, 16.0 },
                    { 165, 35m, 33, 20.0 },
                    { 166, 15m, 34, 4.0 },
                    { 167, 20m, 34, 8.0 },
                    { 168, 25m, 34, 12.0 },
                    { 169, 30m, 34, 16.0 },
                    { 170, 35m, 34, 20.0 },
                    { 171, 15m, 35, 4.0 },
                    { 172, 20m, 35, 8.0 },
                    { 173, 25m, 35, 12.0 },
                    { 174, 30m, 35, 16.0 },
                    { 175, 35m, 35, 20.0 },
                    { 176, 15m, 36, 4.0 },
                    { 177, 20m, 36, 8.0 },
                    { 178, 25m, 36, 12.0 },
                    { 179, 30m, 36, 16.0 },
                    { 180, 35m, 36, 20.0 },
                    { 181, 15m, 37, 4.0 },
                    { 182, 20m, 37, 8.0 },
                    { 183, 25m, 37, 12.0 },
                    { 184, 30m, 37, 16.0 },
                    { 185, 35m, 37, 20.0 },
                    { 186, 15m, 38, 4.0 },
                    { 187, 20m, 38, 8.0 },
                    { 188, 25m, 38, 12.0 },
                    { 189, 30m, 38, 16.0 },
                    { 190, 35m, 38, 20.0 },
                    { 191, 15m, 39, 4.0 },
                    { 192, 20m, 39, 8.0 },
                    { 193, 25m, 39, 12.0 },
                    { 194, 30m, 39, 16.0 },
                    { 195, 35m, 39, 20.0 },
                    { 196, 15m, 40, 4.0 },
                    { 197, 20m, 40, 8.0 },
                    { 198, 25m, 40, 12.0 },
                    { 199, 30m, 40, 16.0 },
                    { 200, 35m, 40, 20.0 },
                    { 201, 15m, 41, 4.0 },
                    { 202, 20m, 41, 8.0 },
                    { 203, 25m, 41, 12.0 },
                    { 204, 30m, 41, 16.0 },
                    { 205, 35m, 41, 20.0 },
                    { 206, 15m, 42, 4.0 },
                    { 207, 20m, 42, 8.0 },
                    { 208, 25m, 42, 12.0 },
                    { 209, 30m, 42, 16.0 },
                    { 210, 35m, 42, 20.0 },
                    { 211, 15m, 43, 4.0 },
                    { 212, 20m, 43, 8.0 },
                    { 213, 25m, 43, 12.0 },
                    { 214, 30m, 43, 16.0 },
                    { 215, 35m, 43, 20.0 },
                    { 216, 15m, 44, 4.0 },
                    { 217, 20m, 44, 8.0 },
                    { 218, 25m, 44, 12.0 },
                    { 219, 30m, 44, 16.0 },
                    { 220, 35m, 44, 20.0 },
                    { 221, 15m, 45, 4.0 },
                    { 222, 20m, 45, 8.0 },
                    { 223, 25m, 45, 12.0 },
                    { 224, 30m, 45, 16.0 },
                    { 225, 35m, 45, 20.0 },
                    { 226, 15m, 46, 4.0 },
                    { 227, 20m, 46, 8.0 },
                    { 228, 25m, 46, 12.0 },
                    { 229, 30m, 46, 16.0 },
                    { 230, 35m, 46, 20.0 },
                    { 231, 15m, 47, 4.0 },
                    { 232, 20m, 47, 8.0 },
                    { 233, 25m, 47, 12.0 },
                    { 234, 30m, 47, 16.0 },
                    { 235, 35m, 47, 20.0 },
                    { 236, 15m, 48, 4.0 },
                    { 237, 20m, 48, 8.0 },
                    { 238, 25m, 48, 12.0 },
                    { 239, 30m, 48, 16.0 },
                    { 240, 35m, 48, 20.0 },
                    { 241, 15m, 49, 4.0 },
                    { 242, 20m, 49, 8.0 },
                    { 243, 25m, 49, 12.0 },
                    { 244, 30m, 49, 16.0 },
                    { 245, 35m, 49, 20.0 },
                    { 246, 15m, 50, 4.0 },
                    { 247, 20m, 50, 8.0 },
                    { 248, 25m, 50, 12.0 },
                    { 249, 30m, 50, 16.0 },
                    { 250, 35m, 50, 20.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppPages_AuthorId",
                table: "AppPages",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_AppUserId",
                table: "CartItems",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentBlocks_AppPageId",
                table: "ContentBlocks",
                column: "AppPageId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentBlocks_AuthorId",
                table: "ContentBlocks",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentBlocks_CategoryId",
                table: "ContentBlocks",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_AppUserId",
                table: "OrderItems",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AppUserId",
                table: "Orders",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_FragranceId",
                table: "Products",
                column: "FragranceId");

            migrationBuilder.CreateIndex(
                name: "IX_WeightPrices_ProductId",
                table: "WeightPrices",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WishListItems_AppUserId",
                table: "WishListItems",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WishListItems_ProductId",
                table: "WishListItems",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "ContentBlocks");

            migrationBuilder.DropTable(
                name: "NewsletterSubscriptions");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "WeightPrices");

            migrationBuilder.DropTable(
                name: "WishListItems");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AppPages");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Fragrances");
        }
    }
}
