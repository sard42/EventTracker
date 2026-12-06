namespace EventTrackerService.Infrastructure;

public static class WebApplicationExtensions
{
    public static WebApplication UseDevTools(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();

        return app;
    }

    public static WebApplication UsePipeline(this WebApplication app)
    {
        app.UseHttpsRedirection();
        app.MapControllers();

        return app;
    }
}
