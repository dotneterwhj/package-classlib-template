using Microsoft.Extensions.DependencyInjection;

namespace MyClassLibrary;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> to register services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds MyClassLibrary services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddMyClassLibrary(this IServiceCollection services)
    {
        services.AddSingleton<IMyService, MyService>();

        return services;
    }
}
