using FoodDelivery.Generator.Domain;
using FoodDelivery.Generator.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Generator.Application;

/// <summary>
/// Фоновый сервис генерации и пакетной отправки заказов при запуске приложения.
/// </summary>
/// <param name="generator">Генератор заказов.</param>
/// <param name="producer">Продюсер сообщений.</param>
/// <param name="configuration">Конфигурация приложения.</param>
/// <param name="logger">Логгер.</param>
public sealed class OrderGeneratorService(
    OrderGenerator generator,
    IProducerService producer,
    IConfiguration configuration,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var batchSize = configuration.GetValue("Generator:BatchSize", 10);
        var payloadLimit = configuration.GetValue("Generator:PayloadLimit", 50);
        var waitTimeSeconds = configuration.GetValue("Generator:WaitTime", 1);

        if (batchSize <= 0 || payloadLimit <= 0 || waitTimeSeconds < 0)
        {
            logger.LogWarning(
                "Invalid generator configuration (BatchSize={BatchSize}, PayloadLimit={PayloadLimit}, WaitTime={WaitTime}). Background generation skipped.",
                batchSize,
                payloadLimit,
                waitTimeSeconds);
            return;
        }

        logger.LogInformation(
            "Starting background order generation: PayloadLimit={PayloadLimit}, BatchSize={BatchSize}, WaitTime={WaitTime}s.",
            payloadLimit,
            batchSize,
            waitTimeSeconds);

        var sent = 0;
        while (sent < payloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var currentBatchSize = Math.Min(batchSize, payloadLimit - sent);
            var batch = generator.Generate(currentBatchSize);

            try
            {
                await producer.SendAsync(batch, stoppingToken);
                sent += currentBatchSize;
                logger.LogInformation("Sent batch of {Count} orders ({Sent}/{Total}).", currentBatchSize, sent, payloadLimit);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send order batch. Retrying after {WaitTime}s.", Math.Max(waitTimeSeconds, 2));
                await Task.Delay(TimeSpan.FromSeconds(Math.Max(waitTimeSeconds, 2)), stoppingToken);
                continue;
            }

            if (sent < payloadLimit && waitTimeSeconds > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(waitTimeSeconds), stoppingToken);
            }
        }

        logger.LogInformation("Background order generation finished. Total sent: {Sent}.", sent);
    }
}
