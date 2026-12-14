using System.Text.Json;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Kafka.Infrastructure.Serializers;

/// <summary>
/// JSON-сериализатор списка заказов <see cref="OrderCreateUpdateDto"/> для Kafka.
/// </summary>
public sealed class FoodDeliveryValueSerializer : ISerializer<IList<OrderCreateUpdateDto>>
{
    /// <inheritdoc/>
    public byte[] Serialize(IList<OrderCreateUpdateDto> data, SerializationContext context)
        => JsonSerializer.SerializeToUtf8Bytes(data);
}
