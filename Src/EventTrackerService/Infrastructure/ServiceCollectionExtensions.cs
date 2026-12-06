using EventTrackerService.Api.Data;
using EventTrackerService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventTrackerService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocServices(this IServiceCollection services)
    {
        services.AddOpenApi();

        return services;
    }

    public static IServiceCollection AddPipelineServices(this IServiceCollection services)
    {
        services.AddControllers().ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(kv => kv.Value?.Errors.Count > 0)
                    .SelectMany(kv => kv.Value!.Errors.Select(e => e.ErrorMessage));
                var result = new ApiResult
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = [.. errors]
                };
                return new BadRequestObjectResult(result);
            };
        });

        return services;
    }

    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<IEventService, EventService>();

        return services;
    }
}
