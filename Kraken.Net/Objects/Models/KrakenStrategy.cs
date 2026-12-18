using Kraken.Net.Enums;

namespace Kraken.Net.Objects.Models
{
    /// <summary>
    /// Added or canceled strategy
    /// </summary>
    [SerializationModel]
    public record KrakenStrategyId
    {
        /// <summary>
        /// ["<c>strategy_id</c>"] Strategy id, empty for validation only
        /// </summary>
        [JsonPropertyName("strategy_id")]
        public string StrategyId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Active trading strategies
    /// </summary>
    [SerializationModel]
    public record KrakenOpenStrategies
    {
        /// <summary>
        /// ["<c>open</c>"] Open and pending strategies keyed by id
        /// </summary>
        [JsonPropertyName("open")]
        public Dictionary<string, KrakenStrategy> Open { get; set; } = new Dictionary<string, KrakenStrategy>();
    }

    /// <summary>
    /// Trading strategy query result
    /// </summary>
    [SerializationModel]
    public record KrakenStrategies
    {
        /// <summary>
        /// ["<c>strategies</c>"] Strategies keyed by id
        /// </summary>
        [JsonPropertyName("strategies")]
        public Dictionary<string, KrakenStrategy> Strategies { get; set; } = new Dictionary<string, KrakenStrategy>();
    }

    /// <summary>
    /// Closed trading strategies
    /// </summary>
    [SerializationModel]
    public record KrakenClosedStrategiesPage
    {
        /// <summary>
        /// ["<c>closed</c>"] Completed, canceled or expired strategies
        /// </summary>
        [JsonPropertyName("closed")]
        public KrakenStrategy[] Closed { get; set; } = Array.Empty<KrakenStrategy>();
        /// <summary>
        /// ["<c>next_cursor</c>"] Cursor for the next page, absent on the last page
        /// </summary>
        [JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }
    }

    /// <summary>
    /// Trading strategy
    /// </summary>
    [SerializationModel]
    public record KrakenStrategy
    {
        /// <summary>
        /// ["<c>strategy_id</c>"] Strategy id
        /// </summary>
        [JsonPropertyName("strategy_id")]
        public string StrategyId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>status</c>"] Current status
        /// </summary>
        [JsonPropertyName("status")]
        public StrategyStatus Status { get; set; }
        /// <summary>
        /// ["<c>reason</c>"] Reason for termination
        /// </summary>
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
        /// <summary>
        /// ["<c>details</c>"] Execution details
        /// </summary>
        [JsonPropertyName("details")]
        public KrakenStrategyDetails Details { get; set; } = default!;
    }

    /// <summary>
    /// Trading strategy details
    /// </summary>
    [SerializationModel]
    public record KrakenStrategyDetails
    {
        /// <summary>
        /// ["<c>strategy_type</c>"] Strategy type
        /// </summary>
        [JsonPropertyName("strategy_type")]
        public StrategyType StrategyType { get; set; }
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>asset_class</c>"] Asset class
        /// </summary>
        [JsonPropertyName("asset_class")]
        public AssetClass AssetClass { get; set; }
        /// <summary>
        /// ["<c>side</c>"] Order side
        /// </summary>
        [JsonPropertyName("side")]
        public OrderSide Side { get; set; }
        /// <summary>
        /// ["<c>ordertype</c>"] Child order type
        /// </summary>
        [JsonPropertyName("ordertype")]
        public OrderType OrderType { get; set; }
        /// <summary>
        /// ["<c>price</c>"] Limit price for child orders
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }
        /// <summary>
        /// ["<c>volume</c>"] Requested base asset quantity
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>filled_volume</c>"] Filled base asset quantity
        /// </summary>
        [JsonPropertyName("filled_volume")]
        public decimal QuantityFilled { get; set; }
        /// <summary>
        /// ["<c>avg_price</c>"] Average execution price, absent before the first fill
        /// </summary>
        [JsonPropertyName("avg_price")]
        public decimal? AveragePrice { get; set; }
        /// <summary>
        /// ["<c>total_cost</c>"] Total execution cost
        /// </summary>
        [JsonPropertyName("total_cost")]
        public decimal TotalCost { get; set; }
        /// <summary>
        /// ["<c>total_fee</c>"] Total fees
        /// </summary>
        [JsonPropertyName("total_fee")]
        public decimal TotalFee { get; set; }
        /// <summary>
        /// ["<c>starttm</c>"] Scheduled start time
        /// </summary>
        [JsonPropertyName("starttm"), JsonConverter(typeof(DateTimeConverter))]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// ["<c>expiretm</c>"] Scheduled end time
        /// </summary>
        [JsonPropertyName("expiretm"), JsonConverter(typeof(DateTimeConverter))]
        public DateTime ExpireTime { get; set; }
    }
}
