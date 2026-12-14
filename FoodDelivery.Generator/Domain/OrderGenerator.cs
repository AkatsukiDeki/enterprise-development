using Bogus;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Domain;

/// <summary>
/// Генератор синтетических заказов <see cref="OrderCreateUpdateDto"/> на базе Bogus.
/// </summary>
public sealed class OrderGenerator
{
    private static readonly Dictionary<int, int[]> SeededRestaurantDishes = new()
    {
        [1] = [1, 2, 3],
        [2] = [4, 5, 6],
        [3] = [7],
        [4] = [8, 9],
        [5] = [10],
        [6] = [11],
        [7] = [12, 13],
        [8] = [14, 15, 16],
        [9] = [17],
        [10] = [18]
    };

    private static readonly int[] AllSeededDishes = [.. SeededRestaurantDishes.Values.SelectMany(d => d)];

    private readonly Faker _faker = new("ru");

    /// <summary>
    /// Генерирует список заказов. Около 20% заказов намеренно содержат некорректные данные
    /// для проверки серверной валидации.
    /// </summary>
    /// <param name="count">Количество заказов для генерации.</param>
    /// <returns>Список сгенерированных DTO заказов.</returns>
    public List<OrderCreateUpdateDto> Generate(int count)
    {
        var result = new List<OrderCreateUpdateDto>(count);
        for (var i = 0; i < count; i++)
        {
            result.Add(GenerateOne());
        }

        return result;
    }

    private OrderCreateUpdateDto GenerateOne()
    {
        var makeInvalid = _faker.Random.Double() < 0.2;
        var restaurantId = _faker.Random.Int(1, 10);
        var customerId = _faker.Random.Int(1, 10);
        var createdAt = _faker.Date.Recent(30, DateTime.UtcNow.AddHours(-2));
        DateTime? deliveredAt = _faker.Random.Bool(0.85f)
            ? createdAt.AddMinutes(_faker.Random.Int(15, 75))
            : null;

        var matchingDishes = SeededRestaurantDishes[restaurantId];
        var itemsCount = _faker.Random.Int(1, Math.Min(3, matchingDishes.Length));
        var items = _faker.Random
            .ListItems(matchingDishes, itemsCount)
            .Select(dishId => new OrderItemCreateUpdateDto(dishId, _faker.Random.Int(1, 4)))
            .ToList();

        if (!makeInvalid)
        {
            return new OrderCreateUpdateDto(customerId, restaurantId, createdAt, deliveredAt, items);
        }

        return _faker.Random.Int(0, 3) switch
        {
            // Несуществующий клиент (выход за диапазон сида 1..10)
            0 => new OrderCreateUpdateDto(_faker.Random.Int(11, 15), restaurantId, createdAt, deliveredAt, items),

            // Несуществующий ресторан (выход за диапазон сида 1..10)
            1 => new OrderCreateUpdateDto(customerId, _faker.Random.Int(11, 15), createdAt, deliveredAt, items),

            // Блюдо из другого ресторана
            2 => new OrderCreateUpdateDto(
                customerId,
                restaurantId,
                createdAt,
                deliveredAt,
                [new OrderItemCreateUpdateDto(
                    _faker.PickRandom(AllSeededDishes.Except(matchingDishes).ToArray()),
                    _faker.Random.Int(1, 3))]),

            // Дата доставки раньше даты создания заказа
            _ => new OrderCreateUpdateDto(customerId, restaurantId, createdAt, createdAt.AddMinutes(-15), items)
        };
    }
}
