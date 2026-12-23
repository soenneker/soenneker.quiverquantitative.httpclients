using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Extensions.Configuration;
using Soenneker.QuiverQuantitative.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.QuiverQuantitative.HttpClients;

public sealed class QuiverQuantitativeOpenApiHttpClient : IQuiverQuantitativeOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.quiverquant.com";

    public QuiverQuantitativeOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(QuiverQuantitativeOpenApiHttpClient), (config: _config, baseUrl: _config["QuiverQuantitative:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var apiKey = state.config.GetStringStrict("QuiverQuantitative:ApiKey");
            var origin = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = origin,
                AllowAutoRedirect = false,
                DelegatingHandlerFactories = [() => new QuiverQuantitativeAuthenticationHandler(origin, apiKey)]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(QuiverQuantitativeOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(QuiverQuantitativeOpenApiHttpClient));
    }
}

