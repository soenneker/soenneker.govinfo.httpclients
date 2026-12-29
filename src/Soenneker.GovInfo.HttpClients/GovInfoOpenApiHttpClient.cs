using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Extensions.Configuration;
using Soenneker.GovInfo.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.GovInfo.HttpClients;

public sealed class GovInfoOpenApiHttpClient : IGovInfoOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.govinfo.gov";

    public GovInfoOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(GovInfoOpenApiHttpClient), (config: _config, baseUrl: _config["GovInfo:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var apiKey = state.config.GetStringStrict("GovInfo:ApiKey");
            var endpoint = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = endpoint,
                DelegatingHandlerFactories = [() => new ApiKeyHandler(endpoint, apiKey)]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(GovInfoOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(GovInfoOpenApiHttpClient));
    }
}
