namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified ticker update
    /// </summary>
    public record KrakenUnifiedOrderBookUpdate
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>checksum</c>"] Checksum
        /// </summary>
        [JsonPropertyName("checksum")]
        public long Checksum { get; set; }
        /// <summary>
        /// ["<c>bids</c>"] Bids
        /// </summary>
        [JsonPropertyName("bids")]
        public KrakenUnifiedOrderBookItem[] Bids { get; set; } = [];
        /// <summary>
        /// ["<c>asks</c>"] Asks
        /// </summary>
        [JsonPropertyName("asks")]
        public KrakenUnifiedOrderBookItem[] Asks { get; set; } = [];
        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
    }

    /// <summary>
    /// Order book item
    /// </summary>
    public record KrakenUnifiedOrderBookItem : ISymbolOrderBookEntry
    {
        /// <summary>
        /// ["<c>qty</c>"] Quantity
        /// </summary>
        [JsonPropertyName("qty")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>price</c>"] Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal Price { get; set; }
    }
}
