using Refit;
using TrafficFetcherWorker;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using TrafficFetcherWorker.BLL.TomTom;
using TrafficFetcherWorker.BLL.Internet;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<TomTomOptions>().BindConfiguration(TomTomOptions.SectionName).ValidateOnStart();
builder.Services.AddRefitGeneratedClient<IConnectivityApi>().ConfigureHttpClient(client =>
{
    client.BaseAddress = new Uri("https://www.google.com");
    client.Timeout = TimeSpan.FromSeconds(3);
}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(5)
}).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
builder.Services.AddRefitGeneratedClient<ITomTomApi>(new RefitSettings
    {
        ContentSerializer = new SystemTextJsonContentSerializer(AppJsonContext.Default.Options)
    })
    .ConfigureHttpClient((provider, client) =>
    {
        var options = provider.GetRequiredService<IOptions<TomTomOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseUrl);
        client.DefaultRequestHeaders.Add("TomTom-Api-Version", options.ApiVersion);
        client.DefaultRequestHeaders.Add("TomTom-Api-Key", options.ApiKey);
    }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    }).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
builder.Services.AddSingleton<InternetCheck>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

[JsonSerializable(typeof(string))]
internal partial class AppJsonContext : JsonSerializerContext;