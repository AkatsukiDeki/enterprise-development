namespace FoodDelivery.ServiceDefaults.Metrics;

/// <summary>
/// Контракт счётчика вызовов HTTP API для OpenTelemetry.
/// </summary>
public interface IApiMeter
{
    /// <summary>
    /// Фиксирует вызов метода контроллера с тегами маршрута и HTTP-статуса.
    /// </summary>
    /// <param name="controller">Имя контроллера.</param>
    /// <param name="method">Имя метода действия.</param>
    /// <param name="httpVerb">HTTP-метод (GET, POST и т. д.).</param>
    /// <param name="statusCode">HTTP-код ответа.</param>
    public void RecordCall(string controller, string method, string httpVerb, int statusCode);
}
