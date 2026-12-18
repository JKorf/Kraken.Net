using Kraken.Net.Objects.Models.Socket;

namespace Kraken.Net.Objects.Models
{
    internal record KrakenMaintenanceEvents
    {
        [JsonPropertyName("events")]
        public KrakenPlannedMaintenance[] Events { get; set; } = [];
    }
}
