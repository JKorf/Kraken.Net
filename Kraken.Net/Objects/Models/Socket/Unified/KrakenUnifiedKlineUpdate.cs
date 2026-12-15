namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified kline/candlestick update
    /// </summary>
    public record KrakenUnifiedKlineUpdate
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>volume</c>"] Volume
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal? Volume { get; set; }
        /// <summary>
        /// ["<c>vwap</c>"] Volume weighted average price
        /// </summary>
        [JsonPropertyName("vwap")]
        public decimal? Vwap { get; set; }
        /// <summary>
        /// ["<c>low</c>"] Low price
        /// </summary>
        [JsonPropertyName("low")]
        public decimal? LowPrice { get; set; }
        /// <summary>
        /// ["<c>high</c>"] High price
        /// </summary>
        [JsonPropertyName("high")]
        public decimal? HighPrice { get; set; }
        /// <summary>
        /// ["<c>open</c>"] Open price
        /// </summary>
        [JsonPropertyName("open")]
        public decimal? OpenPrice { get; set; }
        /// <summary>
        /// ["<c>close</c>"] Close price
        /// </summary>
        [JsonPropertyName("close")]
        public decimal? ClosePrice { get; set; }
        /// <summary>
        /// ["<c>interval_begin</c>"] Open timestamp
        /// </summary>
        [JsonPropertyName("interval_begin")]
        public DateTime OpenTime { get; set; }
        /// <summary>
        /// ["<c>interval</c>"] Kline interval in minutes
        /// </summary>
        [JsonPropertyName("interval")]
        public int Interval { get; set; }
        /// <summary>
        /// ["<c>trades</c>"] Trade count
        /// </summary>
        [JsonPropertyName("trades")]
        public int Trades { get; set; }
        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
    }
}
