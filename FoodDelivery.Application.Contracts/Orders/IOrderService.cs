namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Контракт сервиса для работы с заказами.
/// </summary>
public interface IOrderService : IApplicationService<OrderDto, OrderCreateUpdateDto, int>
{
    /// <summary>
    /// Принимает, валидирует и сохраняет пакет входящих заказов (например, из брокера сообщений).
    /// </summary>
    /// <param name="orders">Список входящих заказов.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию обработки пакета.</returns>
    public Task ReceiveOrdersAsync(IList<OrderCreateUpdateDto> orders, CancellationToken ct = default);
}
