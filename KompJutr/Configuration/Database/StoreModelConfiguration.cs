using Microsoft.EntityFrameworkCore;
using KompJutr.Models.Entities;

namespace KompJutr.Configuration.Database;

public static class StoreModelConfiguration
{
    public static void ConfigureStoreModel(this ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureProducts(modelBuilder);
        ConfigureCartItems(modelBuilder);
        ConfigureOrders(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>()
            .Property(user => user.DisplayName)
            .HasMaxLength(100)
            .IsRequired();
    }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        var category = modelBuilder.Entity<Category>();
        category.Property(item => item.Name).HasMaxLength(100).IsRequired();
        category.Property(item => item.IconName).HasMaxLength(80);
        category.HasIndex(item => item.Name).IsUnique();
        category.HasData(CategorySeedData.All);
    }

    private static void ConfigureProducts(ModelBuilder modelBuilder)
    {
        var product = modelBuilder.Entity<Product>();
        product.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Products_Price", "\"Price\" >= 0");
            table.HasCheckConstraint("CK_Products_Stock", "\"StockQuantity\" >= 0");
        });
        product.Property(item => item.Name).HasMaxLength(160).IsRequired();
        product.Property(item => item.Description).HasMaxLength(5_000).IsRequired();
        product.Property(item => item.Price).HasPrecision(12, 2);
        product.Property(item => item.ImagePath).HasMaxLength(500);
        product.HasIndex(item => new { item.CategoryId, item.IsActive });
        product.HasOne(item => item.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCartItems(ModelBuilder modelBuilder)
    {
        var item = modelBuilder.Entity<CartItem>();
        item.ToTable("CartItems", table =>
            table.HasCheckConstraint("CK_CartItems_Quantity", "\"Quantity\" > 0"));
        item.HasIndex(cartItem => new { cartItem.UserId, cartItem.ProductId }).IsUnique();
        item.HasOne(cartItem => cartItem.User)
            .WithMany(user => user.CartItems)
            .HasForeignKey(cartItem => cartItem.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        item.HasOne(cartItem => cartItem.Product)
            .WithMany(product => product.CartItems)
            .HasForeignKey(cartItem => cartItem.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrders(ModelBuilder modelBuilder)
    {
        var order = modelBuilder.Entity<Order>();
        order.Property(item => item.OrderNumber).HasMaxLength(30).IsRequired();
        order.Property(item => item.Status).HasConversion<string>().HasMaxLength(20);
        order.Property(item => item.Total).HasPrecision(12, 2);
        order.Property(item => item.RecipientName).HasMaxLength(150).IsRequired();
        order.Property(item => item.StreetAddress).HasMaxLength(200).IsRequired();
        order.Property(item => item.PostalCode).HasMaxLength(20).IsRequired();
        order.Property(item => item.City).HasMaxLength(100).IsRequired();
        order.Property(item => item.PhoneNumber).HasMaxLength(40).IsRequired();
        order.Property(item => item.Note).HasMaxLength(1_000);
        order.HasIndex(item => item.OrderNumber).IsUnique();
        order.HasIndex(item => new { item.UserId, item.CreatedAtUtc });
        order.HasOne(item => item.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(item => item.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        var orderItem = modelBuilder.Entity<OrderItem>();
        orderItem.Property(item => item.ProductName).HasMaxLength(160).IsRequired();
        orderItem.Property(item => item.UnitPrice).HasPrecision(12, 2);
        orderItem.Property(item => item.ImagePath).HasMaxLength(500);
        orderItem.HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        orderItem.HasOne(item => item.Product)
            .WithMany(product => product.OrderItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal static class CategorySeedData
{
    public static readonly Category[] All =
    [
        new() { Id = 1, Name = "Procesorji", IconName = "bi-cpu", DisplayOrder = 1 },
        new() { Id = 2, Name = "Grafične kartice", IconName = "bi-gpu-card", DisplayOrder = 2 },
        new() { Id = 3, Name = "Matične plošče", IconName = "bi-motherboard", DisplayOrder = 3 },
        new() { Id = 4, Name = "Pomnilnik RAM", IconName = "bi-memory", DisplayOrder = 4 },
        new() { Id = 5, Name = "SSD in trdi diski", IconName = "bi-device-ssd", DisplayOrder = 5 },
        new() { Id = 6, Name = "Napajalniki", IconName = "bi-plug", DisplayOrder = 6 },
        new() { Id = 7, Name = "Ohišja", IconName = "bi-pc", DisplayOrder = 7 },
        new() { Id = 8, Name = "Hlajenje", IconName = "bi-fan", DisplayOrder = 8 },
        new() { Id = 9, Name = "Monitorji", IconName = "bi-display", DisplayOrder = 9 },
        new() { Id = 10, Name = "Periferija", IconName = "bi-keyboard", DisplayOrder = 10 },
        new() { Id = 11, Name = "Prenosniki", IconName = "bi-laptop", DisplayOrder = 11 },
        new() { Id = 12, Name = "Ostalo", IconName = "bi-three-dots", DisplayOrder = 12 }
    ];
}
