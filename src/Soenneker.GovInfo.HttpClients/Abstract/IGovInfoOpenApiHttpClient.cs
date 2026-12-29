using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.GovInfo.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for GovInfo.
/// </summary>
public interface IGovInfoOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached GovInfo client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
