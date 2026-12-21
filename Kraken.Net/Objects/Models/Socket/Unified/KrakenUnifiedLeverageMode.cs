namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Leverage preference for a derivatives market
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedLeverageMode
    {
        /// <summary>
        /// ["<c>symbol</c>"] Derivatives market identifier
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>max_leverage</c>"] Fixed leverage, or null for cross margin
        /// </summary>
        [JsonPropertyName("max_leverage")]
        public decimal? MaxLeverage { get; set; }
    }
}
