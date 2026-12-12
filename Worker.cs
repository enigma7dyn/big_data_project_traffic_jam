using Cronos;
using TomTom.Mvt;
using Google.Protobuf;
using System.Globalization;
using System.Text.Json.Nodes;
using TrafficFetcherWorker.BLL.TomTom;
using TrafficFetcherWorker.BLL.Internet;

namespace TrafficFetcherWorker;

public partial class Worker(ILogger<Worker> logger, ITomTomApi tomTomApi, InternetCheck internetCheck) : BackgroundService
{
    private const int Zoom = 12;
    private const int XMin = 2859, XMax = 2862;
    private const int YMin = 1366, YMax = 1370;

    private readonly CronExpression _expression = CronExpression.Parse("*/5 * * * *"); // каждые 5 минут
    private readonly JsonFormatter _formatter = new(new JsonFormatter.Settings(formatDefaultValues: true));
    private readonly string _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "TrafficData");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Directory.CreateDirectory(_folder);

        await RunPassAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var next = _expression.GetNextOccurrence(DateTimeOffset.Now, TimeZoneInfo.Local);
            if (next is null) break;

            var delay = next.Value - DateTimeOffset.Now;
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, stoppingToken);

            if (stoppingToken.IsCancellationRequested) break;

            await RunPassAsync(stoppingToken);
        }
    }
    
    private async Task RunPassAsync(CancellationToken ct)
    {
        if (!await internetCheck.IsAvailableAsync(ct))
        {
            LogInternetIsNotAvailable(DateTimeOffset.Now);
            return;
        }

        await FetchAndSaveData(ct);
    }

    private async Task FetchAndSaveData(CancellationToken cancellationToken)
    {
        var fetchedAt = DateTimeOffset.Now;
        var filePath = Path.Combine(_folder,
            $"{fetchedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.ndjson");
        var saved = 0;

        for (var x = XMin; x <= XMax; x++)
        for (var y = YMin; y <= YMax; y++)
        {
            try
            {
                using var resp = await tomTomApi.VectorFlow(Zoom, x, y);
                if (!resp.IsSuccessStatusCode)
                {
                    logger.LogError("{Z}/{X}/{Y} -> {StatusCode}: {Message}", Zoom, x, y,
                        (int)resp.StatusCode, await resp.Content.ReadAsStringAsync(cancellationToken));
                    continue;
                }

                var bytes = await resp.Content.ReadAsByteArrayAsync(cancellationToken);
                var msg = Tile.Parser.ParseFrom(bytes);

                AppendToNdJson(filePath, fetchedAt, x, y, _formatter.Format(msg));
                saved++;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Tile {Z}/{X}/{Y} failed", Zoom, x, y);
            }
        }

        LogPassAtTimeSavedSavedTotalTiles(fetchedAt, saved, (XMax - XMin + 1) * (YMax - YMin + 1));
    }

    private static void AppendToNdJson(string filePath, DateTimeOffset fetchedAt, int x, int y, string tileJson)
    {
        var item = new JsonObject
        {
            ["fetchedTime"] = fetchedAt,
            ["zoom"] = Zoom,
            ["x"] = x,
            ["y"] = y,
            ["data"] = JsonNode.Parse(tileJson)
        };
        File.AppendAllText(filePath, item.ToJsonString() + Environment.NewLine);
    }

    [LoggerMessage(LogLevel.Information, "Pass at {Time}: saved {Saved}/{Total} tiles")]
    partial void LogPassAtTimeSavedSavedTotalTiles(DateTimeOffset time, int saved, int total);

    [LoggerMessage(LogLevel.Warning, "Internet is not available at {Time}")]
    partial void LogInternetIsNotAvailable(DateTimeOffset time);
}