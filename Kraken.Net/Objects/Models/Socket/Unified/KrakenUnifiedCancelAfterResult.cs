namespace Kraken.Net.Objects.Models
{
    /// <summary>
    /// Result of a cancel all orders after request
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedCancelAfterResult
    {
        /// <summary>
        /// ["<c>currentTime</c>"] The current time
        /// </summary>
        [JsonPropertyName("currentTime")]
        public DateTime CurrentTime { get; set; }
        /// <summary>
        /// ["<c>triggerTime</c>"] The trigger time
        /// </summary>
        [JsonPropertyName("triggerTime")]
        public DateTime? TriggerTime { get; set; }
    }
}
