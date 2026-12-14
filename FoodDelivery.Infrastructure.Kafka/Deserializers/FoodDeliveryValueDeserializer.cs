using System.Text.Json;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Infrastructure.Kafka.Deserializers;

/// <summary>
/// JSON-десериализатор списка заказов <see cref="OrderCreateUpdateDto"/> из Kafka.
/// </summary>
public sealed class FoodDeliveryValueDeserializer : IDeserializer<IList<OrderCreateUpdateDto>>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <inheritdoc/>
    public IList<OrderCreateUpdateDto> Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull || data.IsEmpty)
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<OrderCreateUpdateDto>>(data, Options) ?? [];
    }
}
