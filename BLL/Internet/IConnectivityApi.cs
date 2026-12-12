using Refit;

namespace TrafficFetcherWorker.BLL.Internet;

public interface IConnectivityApi
{
    [Head("/generate_204")]
    Task<HttpResponseMessage> PingAsync(CancellationToken ct = default);
}