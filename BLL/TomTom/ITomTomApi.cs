using Refit;

namespace TrafficFetcherWorker.BLL.TomTom;

public interface ITomTomApi
{
    [Get("/maps/orbis/traffic/flow/vector/tile/{zoom}/{x}/{y}?attributes=tags(road_category,relative_speed,absolute_speed,road_closure)")]
    Task<HttpResponseMessage> VectorFlow(int zoom, int x, int y);
}