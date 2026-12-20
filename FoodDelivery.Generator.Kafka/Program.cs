using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Generator;
using FoodDelivery.Generator.Kafka.Infrastructure;
using FoodDelivery.Generator.Kafka.Infrastructure.Serializers;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddKafkaProducer<int, IList<OrderCreateUpdateDto>>(
    "fooddelivery-kafka",
    settings =>
    {
        settings.Config.MessageSendMaxRetries = 5;
        settings.Config.RetryBackoffMs = 1000;
        settings.Config.SocketTimeoutMs = 10000;
    },
    producerBuilder =>
    {
        producerBuilder.SetKeySerializer(new JsonKafkaSerializer<int>());
        producerBuilder.SetValueSerializer(new JsonKafkaSerializer<IList<OrderCreateUpdateDto>>());
    });

builder.Services.AddGeneratorServices<FoodDeliveryKafkaProducer>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseGeneratorServices();

await app.RunAsync();
