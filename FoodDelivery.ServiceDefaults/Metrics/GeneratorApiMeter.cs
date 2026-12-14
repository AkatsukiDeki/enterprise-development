using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace FoodDelivery.ServiceDefaults.Metrics;

/// <summary>
/// Метрика OpenTelemetry для отслеживания обращений к API генератора заказов.
/// </summary>
public sealed class GeneratorApiMeter : IApiMeter, IDisposable
{
    private readonly Meter _meter;
    private readonly Counter<long> _counter;

    /// <summary>
    /// Инициализирует счётчик <c>generator.api.counter</c>.
    /// </summary>
    public GeneratorApiMeter()
    {
        _meter = new Meter(nameof(GeneratorApiMeter));
        _counter = _meter.CreateCounter<long>(
            name: "generator.api.counter",
            unit: "{call}",
            description: "Number of calls to the FoodDelivery generator API.");
    }

    /// <inheritdoc/>
    public void RecordCall(string controller, string method, string httpVerb, int statusCode)
    {
        var tags = new TagList
        {
            { "api.controller", controller },
            { "api.method", method },
            { "http.verb", httpVerb },
            { "http.code", statusCode }
        };

        _counter.Add(1, tags);
    }

    /// <inheritdoc/>
    public void Dispose() => _meter.Dispose();
}
