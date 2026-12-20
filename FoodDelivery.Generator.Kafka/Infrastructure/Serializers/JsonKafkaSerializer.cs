using System.Text.Json;
using Confluent.Kafka;

namespace FoodDelivery.Generator.Kafka.Infrastructure.Serializers;

/// <summary>
/// Обобщённый JSON-сериализатор для сообщений Apache Kafka.
/// </summary>
/// <typeparam name="T">Тип сериализуемого ключа или значения.</typeparam>
public sealed class JsonKafkaSerializer<T> : ISerializer<T>
{
    /// <inheritdoc/>
    public byte[] Serialize(T data, SerializationContext context)
        => JsonSerializer.SerializeToUtf8Bytes(data);
}
