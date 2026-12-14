using System.Text.Json;
using Confluent.Kafka;

namespace FoodDelivery.Infrastructure.Kafka.Deserializers;

/// <summary>
/// JSON-десериализатор целочисленного ключа Kafka.
/// </summary>
public sealed class FoodDeliveryKeyDeserializer : IDeserializer<int>
{
    /// <inheritdoc/>
    public int Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        => isNull || data.IsEmpty ? 0 : JsonSerializer.Deserialize<int>(data);
}
