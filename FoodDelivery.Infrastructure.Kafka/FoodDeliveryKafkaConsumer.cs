using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Infrastructure.Kafka;

/// <summary>
/// Фоновый консьюмер Kafka, принимающий пакеты заказов и передающий их в <see cref="IOrderService"/>.
/// </summary>
/// <param name="consumer">Типизированный Kafka-консьюмер.</param>
/// <param name="scopeFactory">Фабрика DI-областей для получения scoped-сервисов.</param>
/// <param name="configuration">Конфигурация приложения.</param>
/// <param name="logger">Логгер.</param>
public sealed class FoodDeliveryKafkaConsumer(
    IConsumer<int, IList<OrderCreateUpdateDto>> consumer,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<FoodDeliveryKafkaConsumer> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
        => Task.Run(() => ConsumeLoopAsync(stoppingToken), stoppingToken);

    private async Task ConsumeLoopAsync(CancellationToken stoppingToken)
    {
        var topicName = configuration["Kafka:TopicName"];
        if (string.IsNullOrWhiteSpace(topicName))
        {
            logger.LogWarning("Kafka:TopicName is not configured. Kafka consumer will not start.");
            return;
        }

        consumer.Subscribe(topicName);
        logger.LogInformation("Kafka consumer subscribed to topic '{Topic}'.", topicName);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (result?.Message?.Value is null || result.Message.Value.Count == 0)
                    {
                        continue;
                    }

                    using var scope = scopeFactory.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    await orderService.ReceiveOrdersAsync(result.Message.Value, stoppingToken);
                }
                catch (ConsumeException ex)
                {
                    logger.LogWarning(ex, "Kafka consume error on topic '{Topic}'. Retrying in 2s...", topicName);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Unhandled error while processing Kafka message from topic '{Topic}'.", topicName);
                }
            }
        }
        finally
        {
            consumer.Close();
            logger.LogInformation("Kafka consumer closed.");
        }
    }
}
