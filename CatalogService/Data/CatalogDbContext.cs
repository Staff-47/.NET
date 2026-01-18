using CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductDetail> ProductDetails => Set<ProductDetail>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BaseEntity: soft delete global filter
        modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<ProductImage>().HasQueryFilter(i => !i.IsDeleted);

        // Product
        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("Products");
            e.HasKey(p => p.Id);

            e.Property(p => p.Sku)
                .HasMaxLength(64)
                .IsRequired();
            e.HasIndex(p => p.Sku).IsUnique();

            e.Property(p => p.Name)
                .HasMaxLength(200)
                .IsRequired();
            e.HasIndex(p => p.Name);

            e.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            e.Property(p => p.Currency)
                .HasMaxLength(3)
                .IsRequired();

            // CHECK constraints (SQL Server)
            e.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Products_Price_Positive", "[Price] > 0");
                tb.HasCheckConstraint("CK_Products_Currency_Len3", "LEN([Currency]) = 3");
            });
        });

        // Category
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Categories");
            e.HasKey(c => c.Id);

            e.Property(c => c.Name)
                .HasMaxLength(120)
                .IsRequired();
            e.HasIndex(c => c.Name).IsUnique();
        });

        // 1:1 Product <-> ProductDetail (PK==FK)
        modelBuilder.Entity<ProductDetail>(e =>
        {
            e.ToTable("ProductDetails");
            e.HasKey(d => d.ProductId);
            e.HasOne(d => d.Product)
                .WithOne(p => p.Detail)
                .HasForeignKey<ProductDetail>(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            e.Property(d => d.Material).HasMaxLength(80);
            e.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_ProductDetails_WeightKg_Positive", "[WeightKg] IS NULL OR [WeightKg] > 0");
            });
        });

        // 1:N Product -> ProductImages
        modelBuilder.Entity<ProductImage>(e =>
        {
            e.ToTable("ProductImages");
            e.HasKey(i => i.Id);

            e.Property(i => i.Url).HasMaxLength(500).IsRequired();
            e.HasIndex(i => new { i.ProductId, i.SortOrder });

            e.HasOne(i => i.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // M:N Product <-> Category via ProductCategory
        modelBuilder.Entity<ProductCategory>(e =>
        {
            e.ToTable("ProductCategories");
            e.HasKey(pc => new { pc.ProductId, pc.CategoryId });

            e.HasOne(pc => pc.Product)
                .WithMany(p => p.ProductCategories)
                .HasForeignKey(pc => pc.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pc => pc.Category)
                .WithMany(c => c.ProductCategories)
                .HasForeignKey(pc => pc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(pc => pc.CategoryId);
        });
    }
}
