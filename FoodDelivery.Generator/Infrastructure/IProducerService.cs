using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Infrastructure;

/// <summary>
/// Контракт сервиса отправки батчей заказов в брокер сообщений.
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет батч сгенерированных заказов.
    /// </summary>
    /// <param name="batch">Пакет заказов для отправки.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию отправки.</returns>
    public Task SendAsync(IList<OrderCreateUpdateDto> batch, CancellationToken ct = default);
}
