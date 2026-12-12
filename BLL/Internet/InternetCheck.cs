using System.Net;
using System.Net.NetworkInformation;

namespace TrafficFetcherWorker.BLL.Internet;

public class InternetCheck(IConnectivityApi api)
{
    public async Task<bool> IsAvailableAsync(CancellationToken ct = default)
    {
        if (!NetworkInterface.GetIsNetworkAvailable()) return false;
        try
        {
            using var response = await api.PingAsync(ct);
            return response.StatusCode == HttpStatusCode.NoContent;
        }
        catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException)
                                   && !ct.IsCancellationRequested)
        {
            return false;
        }
    }
}