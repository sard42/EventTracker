using EventTrackerService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDocServices()
    .AddPipelineServices()
    .AddAppServices();

builder.Build()
    .UseDevTools()
    .UsePipeline()
    .Run();
