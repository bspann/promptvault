using FluentValidation;
using MediatR;
using PromptVault.API.Middleware;
using PromptVault.Application.Commands.CreatePrompt;
using PromptVault.Application.Common.Behaviors;
using PromptVault.Infrastructure;
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Starting PromptVault API");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog
    builder.Host.UseSerilog();

    // Add Infrastructure (DbContext, Repositories)
    builder.Services.AddInfrastructure(builder.Configuration);

    // Add MediatR for CQRS
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(CreatePromptCommand).Assembly));

    // Add FluentValidation
    builder.Services.AddValidatorsFromAssembly(typeof(CreatePromptCommand).Assembly);

    // Register pipeline behaviors (order matters!)
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

    // Add controllers
    builder.Services.AddControllers();

    // Add Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new()
        {
            Title = "PromptVault API",
            Version = "v1",
            Description = "An API for storing, versioning, and organizing AI prompts."
        });
    });

    // Add health checks
    builder.Services.AddHealthChecks();

    var app = builder.Build();

    // Global error handling
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Swagger (development only by default, but available always for demo)
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseHttpsRedirection();
    app.UseAuthorization();

    // Map endpoints
    app.MapControllers();
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program class accessible for integration tests
public partial class Program { }
