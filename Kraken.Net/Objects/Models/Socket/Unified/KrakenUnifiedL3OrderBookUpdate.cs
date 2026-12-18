namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified level 3 book update
    /// </summary>
    public record KrakenUnifiedL3OrderBookUpdate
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
        public KrakenUnifiedL3OrderBookItem[] Bids { get; set; } = [];
        /// <summary>
        /// ["<c>asks</c>"] Asks
        /// </summary>
        [JsonPropertyName("asks")]
        public KrakenUnifiedL3OrderBookItem[] Asks { get; set; } = [];
    }

    /// <summary>
    /// Order book item
    /// </summary>
    public record KrakenUnifiedL3OrderBookItem
    {
        /// <summary>
        /// ["<c>order_qty</c>"] Quantity
        /// </summary>
        [JsonPropertyName("order_qty")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>limit_price</c>"] Price
        /// </summary>
        [JsonPropertyName("limit_price")]
        public decimal Price { get; set; }
        /// <summary>
        /// ["<c>event</c>"] Event
        /// </summary>
        [JsonPropertyName("event")]
        public string Event { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>order_id</c>"] Order id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>timestamp</c>"] Timestmap
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } 
    }
}
