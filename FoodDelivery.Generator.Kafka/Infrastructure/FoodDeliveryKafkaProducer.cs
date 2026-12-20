using System.Text;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Generator.Infrastructure;

namespace FoodDelivery.Generator.Kafka.Infrastructure;

/// <summary>
/// Асинхронный продюсер Kafka с группировкой по <c>RestaurantId</c> и маршрутизацией сбойных сообщений в DLT.
/// </summary>
/// <param name="producer">Типизированный Kafka-продюсер.</param>
/// <param name="configuration">Конфигурация приложения.</param>
/// <param name="logger">Логгер.</param>
public sealed class FoodDeliveryKafkaProducer(
    IProducer<int, IList<OrderCreateUpdateDto>> producer,
    IConfiguration configuration,
    ILogger<FoodDeliveryKafkaProducer> logger) : IProducerService
{
    /// <inheritdoc/>
    public async Task SendAsync(IList<OrderCreateUpdateDto> batch, CancellationToken ct = default)
    {
        if (batch.Count == 0)
        {
            return;
        }

        var topicName = configuration["Kafka:TopicName"]
            ?? throw new InvalidOperationException("Kafka:TopicName configuration is missing.");
        var dltTopicName = configuration["Kafka:DltTopicName"] ?? $"{topicName}-dlt";

        foreach (var group in batch.GroupBy(o => o.RestaurantId))
        {
            var key = group.Key;
            IList<OrderCreateUpdateDto> payload = group.ToList();

            var message = new Message<int, IList<OrderCreateUpdateDto>>
            {
                Key = key,
                Value = payload
            };

            try
            {
                await producer.ProduceAsync(topicName, message, ct);
            }
            catch (ProduceException<int, IList<OrderCreateUpdateDto>> ex)
            {
                logger.LogError(
                    ex,
                    "Kafka delivery failed for topic {Topic} (RestaurantId={Key}): {Reason}. Routing to DLT {DltTopic}.",
                    topicName,
                    key,
                    ex.Error.Reason,
                    dltTopicName);

                var dltMessage = new Message<int, IList<OrderCreateUpdateDto>>
                {
                    Key = key,
                    Value = payload,
                    Headers =
                    [
                        new Header("dlt-origin-topic", Encoding.UTF8.GetBytes(topicName)),
                        new Header("dlt-error-reason", Encoding.UTF8.GetBytes(ex.Error.Reason))
                    ]
                };

                try
                {
                    await producer.ProduceAsync(dltTopicName, dltMessage, ct);
                }
                catch (Exception dltEx)
                {
                    logger.LogError(dltEx, "Failed to route message to DLT topic {DltTopic}.", dltTopicName);
                }
            }
        }
    }
}
