using HydrangeaGarden.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HydrangeaGarden.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Plant> Plants { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var moneyConverter = new ValueConverter<decimal, long>(
            value => decimal.ToInt64(decimal.Round(value * 100m, 0, MidpointRounding.AwayFromZero)),
            value => value / 100m);

        modelBuilder.Entity<Plant>()
            .Property(p => p.Price)
            .HasConversion(moneyConverter);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasConversion(moneyConverter);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasConversion(moneyConverter);


        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Plant)
            .WithMany()
            .HasForeignKey(oi => oi.PlantId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Order>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();
        
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Plant)
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "Волотисті гортензії",
                Description = "Гортензії з конусоподібними суцвіттями"
            },
            new Category
            {
                Id = 2,
                Name = "Деревоподібні гортензії",
                Description = "Гортензії з великими округлими суцвіттями"
            },
            new Category
            {
                Id = 3,
                Name = "Крупнолисті гортензії",
                Description = "Гортензії з великими декоративними квітами"
            }
        );

        modelBuilder.Entity<Plant>().HasData(
            new Plant
            {
                Id = 1,
                Name = "Limelight",
                Description = "Популярний сорт волотистої гортензії з великими суцвіттями, які змінюють колір протягом сезону.",
                Price = 350,
                StockQuantity = 25,
                ImageUrl="/images/plants/limelight.jpg",
                Height = 200,
                FloweringPeriod = "Липень – вересень",
                Hardiness = "Висока",
                CategoryId = 1
            },
            new Plant
            {
                Id = 2,
                Name = "Vanille Fraise",
                Description = "Декоративний сорт з білими суцвіттями, які поступово набувають рожевого відтінку.",
                Price = 420,
                StockQuantity = 18,
                ImageUrl="/images/plants/vanille-fraise.jpg",
                Height = 180,
                FloweringPeriod = "Липень – жовтень",
                Hardiness = "Висока",
                CategoryId = 1
            },
            new Plant
            {
                Id = 3,
                Name = "Annabelle",
                Description = "Деревоподібна гортензія з великими кулястими білими суцвіттями.",
                Price = 300,
                StockQuantity = 30,
                ImageUrl="/images/plants/annabelle.jpg",
                Height = 150,
                FloweringPeriod = "Червень – вересень",
                Hardiness = "Висока",
                CategoryId = 2
            },
            new Plant
            {
                Id = 4,
                Name = "Endless Summer",
                Description = "Крупнолиста гортензія з тривалим періодом цвітіння.",
                Price = 500,
                StockQuantity = 12,
                ImageUrl="/images/plants/endless-summer.jpg",
                Height = 120,
                FloweringPeriod = "Червень – вересень",
                Hardiness = "Середня",
                CategoryId = 3
            },
            new Plant
            {
                Id = 5,
                Name = "Pinky Winky",
                Description = "Волотиста гортензія з великими конусоподібними суцвіттями, які змінюють біле забарвлення на рожеве.",
                Price = 390,
                StockQuantity = 20,
                ImageUrl = "/images/plants/pinky-winky.png",
                Height = 180,
                FloweringPeriod = "Липень – вересень",
                Hardiness = "Висока",
                CategoryId = 1
            },
            new Plant
            {
                Id = 6,
                Name = "Phantom",
                Description = "Відомий сорт волотистої гортензії з дуже великими кремово-білими суцвіттями.",
                Price = 450,
                StockQuantity = 15,
                ImageUrl = "/images/plants/phantom.jpg",
                Height = 200,
                FloweringPeriod = "Липень – жовтень",
                Hardiness = "Висока",
                CategoryId = 1
            },
            new Plant
            {
                Id = 7,
                Name = "Sundae Fraise",
                Description = "Компактна волотиста гортензія з білими суцвіттями, що поступово набувають рожевого відтінку.",
                Price = 380,
                StockQuantity = 22,
                ImageUrl = "/images/plants/sundae-fraise.jpeg",
                Height = 120,
                FloweringPeriod = "Липень – вересень",
                Hardiness = "Висока",
                CategoryId = 1
            },
            new Plant
            {
                Id = 8,
                Name = "Incrediball",
                Description = "Деревоподібна гортензія з великими щільними білими суцвіттями та міцними пагонами.",
                Price = 410,
                StockQuantity = 14,
                ImageUrl = "/images/plants/incrediball.jpg",
                Height = 150,
                FloweringPeriod = "Червень – вересень",
                Hardiness = "Висока",
                CategoryId = 2
            },
            new Plant
            {
                Id = 9,
                Name = "Nikko Blue",
                Description = "Крупнолиста гортензія з великими блакитними суцвіттями, колір яких залежить від кислотності ґрунту.",
                Price = 460,
                StockQuantity = 13,
                ImageUrl = "/images/plants/nikko-blue.png",
                Height = 120,
                FloweringPeriod = "Червень – серпень",
                Hardiness = "Середня",
                CategoryId = 3
            },
            new Plant
            {
                Id = 10,
                Name = "You & Me Together",
                Description = "Декоративна крупнолиста гортензія з махровими рожевими квітами.",
                Price = 490,
                StockQuantity = 10,
                ImageUrl = "/images/plants/you-and-me-together.jpg",
                Height = 100,
                FloweringPeriod = "Червень – вересень",
                Hardiness = "Середня",
                CategoryId = 3
            },
            new Plant
            {
                Id = 11,
                Name = "Schloss Wackerbarth",
                Description = "Незвичайна крупнолиста гортензія з квітами, що поєднують зелені, червоні та сині відтінки.",
                Price = 520,
                StockQuantity = 9,
                ImageUrl = "/images/plants/schloss-wackerbarth.jpg",
                Height = 100,
                FloweringPeriod = "Червень – вересень",
                Hardiness = "Середня",
                CategoryId = 3
            }
        );
    }
}
