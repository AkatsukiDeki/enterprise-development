using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Infrastructure.Kafka;
using FoodDelivery.Infrastructure.Kafka.Deserializers;

namespace FoodDelivery.Api;

/// <summary>
/// Методы расширения для условного подключения Kafka-консьюмера в <c>FoodDelivery.Api</c>.
/// </summary>
public static class KafkaConsumerExtensions
{
    /// <summary>
    /// Регистрирует Kafka-консьюмер и фоновый сервис при наличии конфигурации <c>Kafka:TopicName</c>.
    /// Если Kafka не сконфигурирована, API продолжает работу в автономном режиме.
    /// </summary>
    /// <param name="builder">Построитель веб-приложения.</param>
    /// <returns>Построитель веб-приложения.</returns>
    public static IHostApplicationBuilder AddKafkaConsumerService(this IHostApplicationBuilder builder)
    {
        var busType = builder.Configuration["BusType"];
        var topicName = builder.Configuration["Kafka:TopicName"];

        if (string.IsNullOrWhiteSpace(topicName) ||
            (!string.IsNullOrWhiteSpace(busType) && !busType.Equals("Kafka", StringComparison.OrdinalIgnoreCase)))
        {
            return builder;
        }

        var consumerGroup = builder.Configuration["Kafka:ConsumerGroup"] ?? "food-delivery-consumer";

        builder.AddKafkaConsumer<int, IList<OrderCreateUpdateDto>>(
            "fooddelivery-kafka",
            settings =>
            {
                settings.Config.GroupId = consumerGroup;
                settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
                settings.Config.AllowAutoCreateTopics = true;
            },
            consumerBuilder =>
            {
                consumerBuilder.SetKeyDeserializer(new JsonKafkaDeserializer<int>());
                consumerBuilder.SetValueDeserializer(new JsonKafkaDeserializer<IList<OrderCreateUpdateDto>>());
            });

        builder.Services.AddHostedService<FoodDeliveryKafkaConsumer>();
        return builder;
    }
}
