using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Контекст базы данных Entity Framework Core для службы доставки еды.
/// </summary>
/// <param name="options">Параметры конфигурации контекста БД.</param>
public sealed class FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Таблица категорий блюд.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Таблица ресторанов.
    /// </summary>
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    /// <summary>
    /// Таблица клиентов.
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Таблица блюд.
    /// </summary>
    public DbSet<Dish> Dishes => Set<Dish>();

    /// <summary>
    /// Таблица заказов.
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Таблица позиций заказов.
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FoodDeliveryDbContext).Assembly);
        SeedInitialData(modelBuilder);
    }

    private static void SeedInitialData(ModelBuilder modelBuilder)
    {
        var seed = new TestData();

        modelBuilder.Entity<Category>().HasData(seed.Categories);
        modelBuilder.Entity<Restaurant>().HasData(seed.Restaurants);
        modelBuilder.Entity<Customer>().HasData(seed.Customers);

        // Для сущностей со связями в EF Core HasData необходимо передавать значения теневых FK без навигационных ссылок.
        modelBuilder.Entity<Dish>().HasData(
            seed.Dishes.Select(d => new
            {
                d.Id,
                d.Name,
                d.Description,
                d.WeightGrams,
                d.Price,
                CategoryId = d.Category.Id,
                RestaurantId = d.Restaurant.Id
            }));

        modelBuilder.Entity<Order>().HasData(
            seed.Orders.Select(o => new
            {
                o.Id,
                CustomerId = o.Customer.Id,
                RestaurantId = o.Restaurant.Id,
                o.CreatedAt,
                o.DeliveredAt
            }));

        modelBuilder.Entity<OrderItem>().HasData(
            seed.Orders.SelectMany(o => o.Items.Select(i => new
            {
                i.Id,
                OrderId = o.Id,
                DishId = i.Dish.Id,
                i.Quantity
            })));
    }
}
