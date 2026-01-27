using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PromptVault.Application.Interfaces;
using PromptVault.Infrastructure.Persistence;
using PromptVault.Infrastructure.Repositories;

namespace PromptVault.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers Infrastructure layer services with the DI container.
    /// Called from the API layer's Program.cs.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        // Register repositories
        services.AddScoped<IPromptRepository, PromptRepository>();
        services.AddScoped<ICollectionRepository, CollectionRepository>();

        return services;
    }
}
