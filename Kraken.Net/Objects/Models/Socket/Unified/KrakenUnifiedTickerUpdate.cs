namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified ticker update
    /// </summary>
    public record KrakenUnifiedTickerUpdate
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>bid</c>"] Price of best bid
        /// </summary>
        [JsonPropertyName("bid")]
        public decimal? BestBidPrice { get; set; }
        /// <summary>
        /// ["<c>bid_qty</c>"] Quantity of the best bid
        /// </summary>
        [JsonPropertyName("bid_qty")]
        public decimal? BestBidQuantity { get; set; }
        /// <summary>
        /// ["<c>ask</c>"] Price of best ask
        /// </summary>
        [JsonPropertyName("ask")]
        public decimal? BestAskPrice { get; set; }
        /// <summary>
        /// ["<c>ask_qty</c>"] Quantity of the best ask
        /// </summary>
        [JsonPropertyName("ask_qty")]
        public decimal? BestAskQuantity { get; set; }
        /// <summary>
        /// ["<c>last</c>"] Last trade price
        /// </summary>
        [JsonPropertyName("last")]
        public decimal? LastPrice { get; set; }
        /// <summary>
        /// ["<c>volume</c>"] Volume
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal Volume { get; set; }
        /// <summary>
        /// ["<c>volume_quote</c>"] Trading volume in the quote asset over the last 24 hours.
        /// </summary>
        [JsonPropertyName("volume_quote")]
        public decimal? VolumeQuote { get; set; }
        /// <summary>
        /// ["<c>suspended</c>"] Whether trading is suspended.
        /// </summary>
        [JsonPropertyName("suspended")]
        public bool? Suspended { get; set; }
        /// <summary>
        /// ["<c>open</c>"] Opening price over the last 24 hours.
        /// </summary>
        [JsonPropertyName("open")]
        public decimal? OpenPrice { get; set; }
        /// <summary>
        /// ["<c>mark</c>"] Mark price of the contract.
        /// </summary>
        [JsonPropertyName("mark")]
        public decimal? MarkPrice { get; set; }
        /// <summary>
        /// ["<c>premium</c>"] Current futures premium.
        /// </summary>
        [JsonPropertyName("premium")]
        public decimal? Premium { get; set; }
        /// <summary>
        /// ["<c>open_interest</c>"] Open interest.
        /// </summary>
        [JsonPropertyName("open_interest")]
        public decimal? OpenInterest { get; set; }
        /// <summary>
        /// ["<c>funding_rate</c>"] Current absolute funding rate.
        /// </summary>
        [JsonPropertyName("funding_rate")]
        public decimal? FundingRate { get; set; }
        /// <summary>
        /// ["<c>funding_rate_prediction</c>"] Predicted absolute funding rate.
        /// </summary>
        [JsonPropertyName("funding_rate_prediction")]
        public decimal? FundingRatePrediction { get; set; }
        /// <summary>
        /// ["<c>relative_funding_rate</c>"] Current relative funding rate.
        /// </summary>
        [JsonPropertyName("relative_funding_rate")]
        public decimal? RelativeFundingRate { get; set; }
        /// <summary>
        /// ["<c>relative_funding_rate_prediction</c>"] Predicted relative funding rate.
        /// </summary>
        [JsonPropertyName("relative_funding_rate_prediction")]
        public decimal? RelativeFundingRatePrediction { get; set; }
        /// <summary>
        /// ["<c>trades</c>"] Trade count over the last 24 hours.
        /// </summary>
        [JsonPropertyName("trades")]
        public long? Trades { get; set; }
        /// <summary>
        /// ["<c>next_funding_rate_time</c>"] Time of the next funding rate calculation.
        /// </summary>
        [JsonPropertyName("next_funding_rate_time")]
        public DateTime? NextFundingRateTime { get; set; }
        /// <summary>
        /// ["<c>vwap</c>"] Volume weighted average price of last 24 hours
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
        /// ["<c>change</c>"] Price change in the last 24 hours
        /// </summary>
        [JsonPropertyName("change")]
        public decimal? PriceChange { get; set; }
        /// <summary>
        /// ["<c>change_pct</c>"] Price change percentage in last 24 hours
        /// </summary>
        [JsonPropertyName("change_pct")]
        public decimal? PriceChangePercentage { get; set; }
        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
    }
}
