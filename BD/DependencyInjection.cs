using BD.Data;
using BD.Repositories;
using BD.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BD;

/// <summary>
/// Extension methods for configuring BD layer services
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds BD layer services including DbContext and repositories
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="connectionString">Database connection string</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddBdLayer(this IServiceCollection services, string connectionString)
    {
        // Register DbContext
        services.AddDbContext<GestionTareasDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register individual repositories (optional, since UnitOfWork provides access)
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ITareaRepository, TareaRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IChecklistItemRepository, ChecklistItemRepository>();
        services.AddScoped<INotasTareaRepository, NotasTareaRepository>();
        services.AddScoped<ITareaDependenciaRepository, TareaDependenciaRepository>();

        return services;
    }
}
