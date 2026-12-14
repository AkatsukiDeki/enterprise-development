using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Generator.Domain;
using FoodDelivery.Generator.Infrastructure;
using FoodDelivery.ServiceDefaults.Metrics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Generator.Presentation;

/// <summary>
/// Контроллер ручного запуска генерации и отправки батчей заказов.
/// </summary>
/// <param name="generator">Генератор заказов.</param>
/// <param name="producer">Продюсер сообщений.</param>
/// <param name="apiMeter">Счётчик метрик API.</param>
[ApiController]
[Route("api/[controller]")]
public sealed class GeneratorController(
    OrderGenerator generator,
    IProducerService producer,
    IApiMeter apiMeter) : ControllerBase
{
    /// <summary>
    /// Генерирует заказы и отправляет их в брокер батчами.
    /// </summary>
    /// <param name="batchSize">Размер одного батча (больше 0).</param>
    /// <param name="payloadLimit">Общее количество заказов (больше 0).</param>
    /// <param name="waitTime">Пауза между батчами в секундах (неотрицательное число).</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Список всех сгенерированных и отправленных заказов.</returns>
    [HttpGet]
    [EndpointSummary("Сгенерировать и отправить пакет заказов")]
    [EndpointDescription("Генерирует указанное количество заказов, отправляет их в Kafka батчами и возвращает сгенерированный список.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<OrderCreateUpdateDto>>> Generate(
        [FromQuery] int batchSize = 10,
        [FromQuery] int payloadLimit = 10,
        [FromQuery] int waitTime = 1,
        CancellationToken ct = default)
    {
        if (batchSize <= 0 || payloadLimit <= 0 || waitTime < 0)
        {
            apiMeter.RecordCall(nameof(GeneratorController), nameof(Generate), HttpMethods.Get, StatusCodes.Status400BadRequest);
            return BadRequest("Parameters batchSize and payloadLimit must be positive, and waitTime must be non-negative.");
        }

        var allGenerated = new List<OrderCreateUpdateDto>(payloadLimit);

        while (allGenerated.Count < payloadLimit)
        {
            var currentBatchSize = Math.Min(batchSize, payloadLimit - allGenerated.Count);
            var batch = generator.Generate(currentBatchSize);

            await producer.SendAsync(batch, ct);
            allGenerated.AddRange(batch);

            if (allGenerated.Count < payloadLimit && waitTime > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(waitTime), ct);
            }
        }

        apiMeter.RecordCall(nameof(GeneratorController), nameof(Generate), HttpMethods.Get, StatusCodes.Status200OK);
        return Ok(allGenerated);
    }
}
