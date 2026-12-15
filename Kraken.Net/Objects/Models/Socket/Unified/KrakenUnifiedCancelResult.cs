namespace Kraken.Net.Objects.Models
{
    /// <summary>
    /// Result of a cancel request
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedCancelResult
    {
        /// <summary>
        /// ["<c>count</c>"] Amount of canceled orders
        /// </summary>
        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
