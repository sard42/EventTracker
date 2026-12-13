using Asp.Versioning;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

using EventTrackerService.Api.Data;
using EventTrackerService.Repositories;
using EventTrackerService.Services;


namespace EventTrackerService.Infrastructure;

/// <summary>
/// Предоставляет методы расширения для регистрации и настройки зависимостей.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует и настраивает зависимости для документирования Api.
    /// </summary>
    /// <param name="services">Коллекция дескрипторов.</param>
    /// <returns>Коллекция дескрипторов.</returns>
    public static IServiceCollection AddDocServices(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.ApiVersionReader = new HeaderApiVersionReader("X-API-Version");
            options.ReportApiVersions = true;
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .AddMvc();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);

            options.SwaggerDoc("v1", new OpenApiInfo { Title = "EventTracker V1", Version = "v1" });
        });

        return services;
    }

    /// <summary>
    /// Регистрирует и настраивает зависимости пайплайна.
    /// </summary>
    /// <param name="services">Коллекция дескрипторов.</param>
    /// <returns>Коллекция дескрипторов.</returns>
    public static IServiceCollection AddPipelineServices(this IServiceCollection services)
    {
        services.AddControllers().ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(kv => kv.Value?.Errors.Count > 0)
                    .SelectMany(kv => kv.Value!.Errors.Select(e => e.ErrorMessage));
                var result = new ApiResult
                {
                    Errors = [.. errors]
                };
                return new BadRequestObjectResult(result);
            };
        });

        return services;
    }

    /// <summary>
    /// Регистрирует и настраивает внедряемые зависимости веб приложения.
    /// </summary>
    /// <param name="services">Коллекция дескрипторов.</param>
    /// <returns>Коллекция дескрипторов.</returns>
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<IEventRepository, InMemoryEventRepository>();
        services.AddScoped<IEventService, EventService>();

        return services;
    }
}
