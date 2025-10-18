using Microsoft.EntityFrameworkCore;
using SkinScene.Models;

namespace SkinScene.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        // Seed-data kategorier
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "Hudvård",
                Image = "https://example.com/skincare.jpg",
                Slug = "hudvard"
            },
            new Category
            {
                Id = 2,
                Name = "Smink",
                Image = "https://example.com/makeup.jpg",
                Slug = "smink"
            }
        );

        // Seed-data produkter
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Ansiktskräm",
                Description = "En återfuktande ansiktskräm för torr hy.",
                Price = 199.00m,
                Image = "https://example.com/cream.jpg",
                Slug = "ansiktskram",
                CategoryId = 1
            },
            new Product
            {
                Id = 2,
                Name = "Serum",
                Description = "Lystergivande serum med vitamin C.",
                Price = 249.00m,
                Image = "https://example.com/serum.jpg",
                Slug = "serum",
                CategoryId = 1
            },
            new Product
            {
                Id = 3,
                Name = "BB Cream",
                Description = "Lätt foundation som även återfuktar huden.",
                Price = 299.00m,
                Image = "https://example.com/bbcream.jpg",
                Slug = "bb-cream",
                CategoryId = 2
            }
        );

        // Seed-data testanv
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "$2a$11$vEPnIf4U6raj8n1nIhXfauA1.4F5TOjbrYyqnO/2PcrAU7SabQczG",
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Username = "johndoe",
                PasswordHash = "$2a$11$G.OtrnujLDX51jS8mrsCAeGkFnWe80BI/zhNlOdTndBTlIqB7XPra",
                Role = "User"
            }
        );
    }
}