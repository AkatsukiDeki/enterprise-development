using System.Text.Json;
using Confluent.Kafka;

namespace FoodDelivery.Generator.Kafka.Infrastructure.Serializers;

/// <summary>
/// JSON-сериализатор целочисленного ключа партиционирования Kafka.
/// </summary>
public sealed class FoodDeliveryKeySerializer : ISerializer<int>
{
    /// <inheritdoc/>
    public byte[] Serialize(int data, SerializationContext context)
        => JsonSerializer.SerializeToUtf8Bytes(data);
}
