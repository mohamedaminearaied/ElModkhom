
using ElModkhom.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options)
{
    // Catalogue
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryTranslation> CategoryTranslations => Set<CategoryTranslation>();
    public DbSet<Artisan> Artisans => Set<Artisan>();
    public DbSet<ArtisanTranslation> ArtisanTranslations => Set<ArtisanTranslation>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionTranslation> CollectionTranslations => Set<CollectionTranslation>();

    // Products
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductTranslation> ProductTranslations => Set<ProductTranslation>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    // Product attributes
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ProductMaterial> ProductMaterials => Set<ProductMaterial>();
    public DbSet<Color> Colors => Set<Color>();
    public DbSet<ProductColor> ProductColors => Set<ProductColor>();
    public DbSet<Style> Styles => Set<Style>();
    public DbSet<ProductStyle> ProductStyles => Set<ProductStyle>();
    public DbSet<ProductUse> ProductUses => Set<ProductUse>();
    public DbSet<ProductUseLink> ProductUseLinks => Set<ProductUseLink>();
    public DbSet<ProductCollection> ProductCollections => Set<ProductCollection>();

    // Shopping
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    // Orders
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OrderTimelineEvent> OrderTimelineEvents => Set<OrderTimelineEvent>();
    public DbSet<OrderSet> OrderSets => Set<OrderSet>();

    // Reviews and discovery
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<SearchSynonym> SearchSynonyms => Set<SearchSynonym>();
    public DbSet<SearchLog> SearchLogs => Set<SearchLog>();
    public DbSet<ProductView> ProductViews => Set<ProductView>();
    public DbSet<FinderSession> FinderSessions => Set<FinderSession>();

    // Custom ceramic sets
    public DbSet<CartSet> CartSets => Set<CartSet>();
    public DbSet<CartSetItem> CartSetItems => Set<CartSetItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // TABLE NAMES
        // ==========================================

        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<CategoryTranslation>().ToTable("CategoryTranslations");
        modelBuilder.Entity<Artisan>().ToTable("Artisans");
        modelBuilder.Entity<ArtisanTranslation>().ToTable("ArtisanTranslations");
        modelBuilder.Entity<Collection>().ToTable("Collections");
        modelBuilder.Entity<CollectionTranslation>().ToTable("CollectionTranslations");

        modelBuilder.Entity<Product>().ToTable("Products");
        modelBuilder.Entity<ProductTranslation>().ToTable("ProductTranslations");
        modelBuilder.Entity<ProductImage>().ToTable("ProductImages");

        modelBuilder.Entity<Material>().ToTable("Materials");
        modelBuilder.Entity<ProductMaterial>().ToTable("ProductMaterials");
        modelBuilder.Entity<Color>().ToTable("Colors");
        modelBuilder.Entity<ProductColor>().ToTable("ProductColors");
        modelBuilder.Entity<Style>().ToTable("Styles");
        modelBuilder.Entity<ProductStyle>().ToTable("ProductStyles");
        modelBuilder.Entity<ProductUse>().ToTable("ProductUses");
        modelBuilder.Entity<ProductUseLink>().ToTable("ProductUseLinks");
        modelBuilder.Entity<ProductCollection>().ToTable("ProductCollections");

        modelBuilder.Entity<Cart>().ToTable("Carts");
        modelBuilder.Entity<CartItem>().ToTable("CartItems");
        modelBuilder.Entity<Wishlist>().ToTable("Wishlists");
        modelBuilder.Entity<WishlistItem>().ToTable("WishlistItems");

        modelBuilder.Entity<Order>().ToTable("Orders");
        modelBuilder.Entity<OrderItem>().ToTable("OrderItems");
        modelBuilder.Entity<Payment>().ToTable("Payments");
        modelBuilder.Entity<OrderTimelineEvent>().ToTable("OrderTimelineEvents");
        modelBuilder.Entity<OrderSet>().ToTable("OrderSets");

        modelBuilder.Entity<Review>().ToTable("Reviews");
        modelBuilder.Entity<SearchSynonym>().ToTable("SearchSynonyms");
        modelBuilder.Entity<SearchLog>().ToTable("SearchLogs");
        modelBuilder.Entity<ProductView>().ToTable("ProductViews");
        modelBuilder.Entity<FinderSession>().ToTable("FinderSessions");

        modelBuilder.Entity<CartSet>().ToTable("CartSets");
        modelBuilder.Entity<CartSetItem>().ToTable("CartSetItems");

        // ==========================================
        // COMPOSITE PRIMARY KEYS
        // ==========================================

        modelBuilder.Entity<ProductMaterial>()
            .HasKey(pm => new { pm.ProductId, pm.MaterialId });

        modelBuilder.Entity<ProductColor>()
            .HasKey(pc => new { pc.ProductId, pc.ColorId });

        modelBuilder.Entity<ProductStyle>()
            .HasKey(ps => new { ps.ProductId, ps.StyleId });

        modelBuilder.Entity<ProductUseLink>()
            .HasKey(pu => new { pu.ProductId, pu.ProductUseId });

        modelBuilder.Entity<ProductCollection>()
            .HasKey(pc => new { pc.ProductId, pc.CollectionId });

        // ==========================================
        // CATALOGUE RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<CategoryTranslation>()
            .HasOne(ct => ct.Category)
            .WithMany(c => c.Translations)
            .HasForeignKey(ct => ct.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ArtisanTranslation>()
            .HasOne(at => at.Artisan)
            .WithMany(a => a.Translations)
            .HasForeignKey(at => at.ArtisanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CollectionTranslation>()
            .HasOne(ct => ct.Collection)
            .WithMany(c => c.Translations)
            .HasForeignKey(ct => ct.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Artisan)
            .WithMany(a => a.Products)
            .HasForeignKey(p => p.ArtisanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductTranslation>()
            .HasOne(pt => pt.Product)
            .WithMany(p => p.Translations)
            .HasForeignKey(pt => pt.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductImage>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // ==========================================
        // PRODUCT ATTRIBUTE RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Product)
            .WithMany(p => p.ProductMaterials)
            .HasForeignKey(pm => pm.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Material)
            .WithMany(m => m.ProductMaterials)
            .HasForeignKey(pm => pm.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductColor>()
            .HasOne(pc => pc.Product)
            .WithMany(p => p.ProductColors)
            .HasForeignKey(pc => pc.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductColor>()
            .HasOne(pc => pc.Color)
            .WithMany(c => c.ProductColors)
            .HasForeignKey(pc => pc.ColorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductStyle>()
            .HasOne(ps => ps.Product)
            .WithMany(p => p.ProductStyles)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductStyle>()
            .HasOne(ps => ps.Style)
            .WithMany(s => s.ProductStyles)
            .HasForeignKey(ps => ps.StyleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductUseLink>()
            .HasOne(pu => pu.Product)
            .WithMany(p => p.ProductUses)
            .HasForeignKey(pu => pu.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductUseLink>()
            .HasOne(pu => pu.ProductUse)
            .WithMany(pu => pu.ProductUseLinks)
            .HasForeignKey(pu => pu.ProductUseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductCollection>()
            .HasOne(pc => pc.Product)
            .WithMany(p => p.ProductCollections)
            .HasForeignKey(pc => pc.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductCollection>()
            .HasOne(pc => pc.Collection)
            .WithMany(c => c.ProductCollections)
            .HasForeignKey(pc => pc.CollectionId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // CART AND WISHLIST RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WishlistItem>()
            .HasOne(wi => wi.Wishlist)
            .WithMany(w => w.Items)
            .HasForeignKey(wi => wi.WishlistId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WishlistItem>()
            .HasOne(wi => wi.Product)
            .WithMany()
            .HasForeignKey(wi => wi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // ORDER RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderTimelineEvent>()
            .HasOne(te => te.Order)
            .WithMany(o => o.TimelineEvents)
            .HasForeignKey(te => te.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderSet>()
            .HasOne(os => os.Order)
            .WithMany(o => o.OrderSets)
            .HasForeignKey(os => os.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.OrderSet)
            .WithMany(os => os.Items)
            .HasForeignKey(oi => oi.OrderSetId)
            .OnDelete(DeleteBehavior.SetNull);

        // ==========================================
        // CUSTOM CART SET RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<CartSet>()
            .HasOne(cs => cs.Cart)
            .WithMany()
            .HasForeignKey(cs => cs.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CartSetItem>()
            .HasOne(csi => csi.CartSet)
            .WithMany(cs => cs.Items)
            .HasForeignKey(csi => csi.CartSetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CartSetItem>()
            .HasOne(csi => csi.Product)
            .WithMany()
            .HasForeignKey(csi => csi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // REVIEW AND PRODUCT VIEW RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Product)
            .WithMany()
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.OrderItem)
            .WithMany()
            .HasForeignKey(r => r.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductView>()
            .HasOne(pv => pv.Product)
            .WithMany()
            .HasForeignKey(pv => pv.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // ==========================================
        // UNIQUE INDEXES
        // ==========================================

        modelBuilder.Entity<CategoryTranslation>()
            .HasIndex(ct => new { ct.CategoryId, ct.LanguageCode })
            .IsUnique()
            .HasDatabaseName("UQ_CategoryTranslations_Language");

        modelBuilder.Entity<ProductTranslation>()
            .HasIndex(pt => new { pt.ProductId, pt.LanguageCode })
            .IsUnique()
            .HasDatabaseName("UQ_ProductTranslations_Language");

        modelBuilder.Entity<ProductTranslation>()
            .HasIndex(pt => pt.Name)
            .HasDatabaseName("IX_ProductTranslations_Name");

        modelBuilder.Entity<ArtisanTranslation>()
            .HasIndex(at => new { at.ArtisanId, at.LanguageCode })
            .IsUnique();

        modelBuilder.Entity<CollectionTranslation>()
            .HasIndex(ct => new { ct.CollectionId, ct.LanguageCode })
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        modelBuilder.Entity<Collection>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Slug)
            .IsUnique();

        modelBuilder.Entity<Cart>()
            .HasIndex(c => c.UserId)
            .IsUnique();

        modelBuilder.Entity<CartItem>()
            .HasIndex(ci => new { ci.CartId, ci.ProductId })
            .IsUnique();

        modelBuilder.Entity<Wishlist>()
            .HasIndex(w => new { w.UserId, w.Name })
            .IsUnique();

        modelBuilder.Entity<WishlistItem>()
            .HasIndex(wi => new { wi.WishlistId, wi.ProductId })
            .IsUnique();

        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderNumber)
            .IsUnique();

        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.TransactionReference)
            .IsUnique();

        modelBuilder.Entity<Review>()
            .HasIndex(r => new { r.UserId, r.ProductId })
            .IsUnique();

        modelBuilder.Entity<Review>()
            .HasIndex(r => r.OrderItemId)
            .IsUnique();

        modelBuilder.Entity<SearchSynonym>()
            .HasIndex(s => new { s.LanguageCode, s.Term })
            .IsUnique();

        modelBuilder.Entity<CartSetItem>()
            .HasIndex(csi => new { csi.CartSetId, csi.ProductId })
            .IsUnique();

        modelBuilder.Entity<FinderSession>()
            .HasIndex(fs => fs.SessionType);

        // ==========================================
        // STRING LENGTHS
        // ==========================================

        modelBuilder.Entity<Category>()
            .Property(c => c.Slug)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Collection>()
            .Property(c => c.Slug)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(p => p.Slug)
            .HasMaxLength(180)
            .IsRequired();

        modelBuilder.Entity<CategoryTranslation>()
            .Property(ct => ct.LanguageCode).HasMaxLength(5);

        modelBuilder.Entity<CategoryTranslation>()
            .Property(ct => ct.Name).HasMaxLength(150).IsRequired();

        modelBuilder.Entity<ArtisanTranslation>()
            .Property(at => at.LanguageCode).HasMaxLength(5);

        modelBuilder.Entity<CollectionTranslation>()
            .Property(ct => ct.LanguageCode).HasMaxLength(5);

        modelBuilder.Entity<ProductTranslation>()
            .Property(pt => pt.LanguageCode).HasMaxLength(5);

        modelBuilder.Entity<ProductTranslation>()
            .Property(pt => pt.Name).HasMaxLength(200).IsRequired();

        modelBuilder.Entity<CategoryTranslation>()
            .Property(ct => ct.Description).HasColumnType("text");

        modelBuilder.Entity<ProductTranslation>()
            .Property(pt => pt.Description).HasColumnType("text");

        modelBuilder.Entity<Artisan>()
            .Property(a => a.Region).HasMaxLength(100);

        modelBuilder.Entity<Artisan>()
            .Property(a => a.Locality).HasMaxLength(100);

        modelBuilder.Entity<Artisan>()
            .Property(a => a.ProfileImageUrl).HasMaxLength(500);

        modelBuilder.Entity<Collection>()
            .Property(c => c.CoverImageUrl).HasMaxLength(500);

        // User identifiers
        modelBuilder.Entity<Cart>()
            .Property(c => c.UserId).HasMaxLength(255);

        modelBuilder.Entity<Wishlist>()
            .Property(w => w.UserId).HasMaxLength(255);

        modelBuilder.Entity<Order>()
            .Property(o => o.UserId).HasMaxLength(255);

        modelBuilder.Entity<Review>()
            .Property(r => r.UserId).HasMaxLength(255);

        modelBuilder.Entity<SearchLog>()
            .Property(s => s.UserId).HasMaxLength(255);

        modelBuilder.Entity<ProductView>()
            .Property(pv => pv.UserId).HasMaxLength(255);

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.UserId).HasMaxLength(255);

        modelBuilder.Entity<Order>()
            .Property(o => o.ShippingCostSetByAdminId).HasMaxLength(255);

        modelBuilder.Entity<OrderTimelineEvent>()
            .Property(te => te.CreatedByUserId).HasMaxLength(255);

        // ==========================================
        // DECIMAL PRECISION
        // ==========================================

        modelBuilder.Entity<Product>()
            .Property(p => p.Price).HasPrecision(10, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.LengthCm).HasPrecision(8, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.WidthCm).HasPrecision(8, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.HeightCm).HasPrecision(8, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.Subtotal).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.ShippingCost).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.DiscountAmount).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.GiftPackagingCost).HasPrecision(10, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount).HasPrecision(10, 2);

        modelBuilder.Entity<CartSet>()
            .Property(cs => cs.DiscountAmount).HasPrecision(10, 2);

        modelBuilder.Entity<OrderSet>()
            .Property(os => os.DiscountAmount).HasPrecision(10, 2);

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.BudgetMin).HasPrecision(10, 2);

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.BudgetMax).HasPrecision(10, 2);

        // ==========================================
        // DATABASE DEFAULTS AND SPECIAL TYPES
        // ==========================================

        modelBuilder.Entity<Category>()
            .Property(c => c.IsActive).HasDefaultValue(true);

        modelBuilder.Entity<Category>()
            .Property(c => c.DisplayOrder).HasDefaultValue(0);

        modelBuilder.Entity<Category>()
            .Property(c => c.CreatedAt)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        modelBuilder.Entity<Artisan>()
            .Property(a => a.IsActive).HasDefaultValue(true);

        modelBuilder.Entity<Artisan>()
            .Property(a => a.CreatedAt)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        modelBuilder.Entity<Collection>()
            .Property(c => c.IsActive).HasDefaultValue(true);

        modelBuilder.Entity<Collection>()
            .Property(c => c.CreatedAt)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        modelBuilder.Entity<Product>()
            .Property(p => p.StockQuantity).HasDefaultValue(0);

        modelBuilder.Entity<Product>()
            .Property(p => p.IsHandmade).HasDefaultValue(true);

        modelBuilder.Entity<Product>()
            .Property(p => p.IsCustomizable).HasDefaultValue(false);

        modelBuilder.Entity<Product>()
            .Property(p => p.IsActive).HasDefaultValue(true);

        modelBuilder.Entity<Product>()
            .Property(p => p.CreatedAt)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        modelBuilder.Entity<Product>()
            .Property(p => p.UpdatedAt)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .ValueGeneratedOnAddOrUpdate();

        // Finder session
        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.PreferencesJson)
            .HasColumnType("json")
            .IsRequired();

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.SessionType)
            .HasMaxLength(30)
            .HasDefaultValue("CeramicFinder")
            .IsRequired();

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.Occasion).HasMaxLength(80);

        modelBuilder.Entity<FinderSession>()
            .Property(fs => fs.RecipientType).HasMaxLength(80);
    }
}
