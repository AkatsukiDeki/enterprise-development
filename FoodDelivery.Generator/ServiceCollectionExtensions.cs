using FoodDelivery.Generator.Application;
using FoodDelivery.Generator.Domain;
using FoodDelivery.Generator.Infrastructure;
using FoodDelivery.Generator.Presentation;
using FoodDelivery.ServiceDefaults.Metrics;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace FoodDelivery.Generator;

/// <summary>
/// Методы расширения для подключения общей инфраструктуры генератора заказов.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует генератор заказов, продюсер, метрики OpenTelemetry, контроллер и OpenAPI.
    /// </summary>
    /// <typeparam name="TProducer">Реализация продюсера сообщений.</typeparam>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <returns>Коллекция сервисов DI.</returns>
    public static IServiceCollection AddGeneratorServices<TProducer>(this IServiceCollection services)
        where TProducer : class, IProducerService
    {
        services.AddSingleton<OrderGenerator>();
        services.AddSingleton<IApiMeter, GeneratorApiMeter>();
        services.AddSingleton<IProducerService, TProducer>();
        services.AddHostedService<OrderGeneratorService>();

        services.AddControllers()
            .AddApplicationPart(typeof(GeneratorController).Assembly);
        services.AddOpenApi();

        return services;
    }

    /// <summary>
    /// Подключает маршрутизацию контроллеров генератора, OpenAPI и Scalar в среде Development.
    /// </summary>
    /// <param name="app">Экземпляр веб-приложения.</param>
    /// <returns>Экземпляр веб-приложения.</returns>
    public static WebApplication UseGeneratorServices(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapControllers();
        return app;
    }
}
