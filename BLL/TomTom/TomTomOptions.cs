using System.ComponentModel.DataAnnotations;

namespace TrafficFetcherWorker.BLL.TomTom;

public class TomTomOptions
{
    public const string SectionName = "TomTom";
    
    [Url]
    public required string BaseUrl { get; set; } = string.Empty;
    public required string ApiVersion { get; set; } = string.Empty;
    public required string ApiKey { get; set; } = string.Empty;
}