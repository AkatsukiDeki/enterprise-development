using System.Text.Json;
using Confluent.Kafka;

namespace FoodDelivery.Infrastructure.Kafka.Deserializers;

/// <summary>
/// Обобщённый JSON-десериализатор для сообщений Apache Kafka.
/// </summary>
/// <typeparam name="T">Тип десериализуемого ключа или значения.</typeparam>
public sealed class JsonKafkaDeserializer<T> : IDeserializer<T>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <inheritdoc/>
    public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        => isNull || data.IsEmpty ? default! : JsonSerializer.Deserialize<T>(data, Options)!;
}
