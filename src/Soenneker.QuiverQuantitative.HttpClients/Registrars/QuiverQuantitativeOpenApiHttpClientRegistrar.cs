using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.QuiverQuantitative.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.QuiverQuantitative.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class QuiverQuantitativeOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="QuiverQuantitativeOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddQuiverQuantitativeOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IQuiverQuantitativeOpenApiHttpClient, QuiverQuantitativeOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="QuiverQuantitativeOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddQuiverQuantitativeOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IQuiverQuantitativeOpenApiHttpClient, QuiverQuantitativeOpenApiHttpClient>();

        return services;
    }
}
