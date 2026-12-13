namespace EventTrackerService.Infrastructure;

/// <summary>
/// Предоставляет методы расширения для настройки <code>WebApplication</code>.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Настраивает инструменты среды разработки.
    /// </summary>
    /// <param name="app">Экземпляр класса <code>WebApplication</code>.</param>
    /// <returns>Экземпляр класса <code>WebApplication</code>.</returns>
    public static WebApplication UseDevTools(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "EventTracker V1");
        });

        return app;
    }

    /// <summary>
    /// Настраивает пайплайн.
    /// </summary>
    /// <param name="app">Экземпляр класса <code>WebApplication</code>.</param>
    /// <returns>Экземпляр класса <code>WebApplication</code>.</returns>
    public static WebApplication UsePipeline(this WebApplication app)
    {
        if (app.Environment.IsProduction())
        {
            app.UseHttpsRedirection();
        }

        app.MapControllers();

        return app;
    }
}
