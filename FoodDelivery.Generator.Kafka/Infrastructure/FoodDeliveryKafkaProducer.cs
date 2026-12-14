using System.Text;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Generator.Infrastructure;

namespace FoodDelivery.Generator.Kafka.Infrastructure;

/// <summary>
/// Продюсер Kafka с группировкой по <c>RestaurantId</c> и маршрутизацией сбойных сообщений в DLT.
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
    public Task SendAsync(IList<OrderCreateUpdateDto> batch, CancellationToken ct = default)
    {
        if (batch.Count == 0)
        {
            return Task.CompletedTask;
        }

        var topicName = configuration["Kafka:TopicName"]
            ?? throw new InvalidOperationException("Kafka:TopicName configuration is missing.");
        var dltTopicName = configuration["Kafka:DltTopicName"] ?? $"{topicName}-dlt";

        var groupedByRestaurant = batch
            .GroupBy(o => o.RestaurantId)
            .ToList();

        foreach (var group in groupedByRestaurant)
        {
            ct.ThrowIfCancellationRequested();

            var key = group.Key;
            IList<OrderCreateUpdateDto> payload = group.ToList();

            var message = new Message<int, IList<OrderCreateUpdateDto>>
            {
                Key = key,
                Value = payload
            };

            producer.Produce(topicName, message, report =>
            {
                if (!report.Error.IsError)
                {
                    return;
                }

                logger.LogError(
                    "Kafka delivery failed for topic {Topic} (RestaurantId={Key}): {Reason}. Routing to DLT {DltTopic}.",
                    topicName,
                    key,
                    report.Error.Reason,
                    dltTopicName);

                var dltMessage = new Message<int, IList<OrderCreateUpdateDto>>
                {
                    Key = key,
                    Value = payload,
                    Headers =
                    [
                        new Header("dlt-origin-topic", Encoding.UTF8.GetBytes(topicName)),
                        new Header("dlt-error-reason", Encoding.UTF8.GetBytes(report.Error.Reason))
                    ]
                };

                try
                {
                    producer.Produce(dltTopicName, dltMessage);
                }
                catch (Exception dltEx)
                {
                    logger.LogError(dltEx, "Failed to route message to DLT topic {DltTopic}.", dltTopicName);
                }
            });
        }

        producer.Flush(ct);
        return Task.CompletedTask;
    }
}
