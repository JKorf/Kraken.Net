using Kraken.Net.Enums;

namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified symbol update
    /// </summary>
    public record KrakenUnifiedSymbolUpdate
    {
        /// <summary>
        /// ["<c>assets</c>"] Assets
        /// </summary>
        [JsonPropertyName("assets")]
        public KrakenUnifiedAssetUpdate[] Assets { get; set; } = [];
        /// <summary>
        /// ["<c>pairs</c>"] Symbols
        /// </summary>
        [JsonPropertyName("pairs")]
        public KrakenUnifiedPairUpdate[] Symbols { get; set; } = [];
    }

    /// <summary>
    /// Asset update
    /// </summary>
    public record KrakenUnifiedAssetUpdate
    {
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>status</c>"] Status
        /// </summary>
        [JsonPropertyName("status")]
        public AssetStatus Status { get; set; }
        /// <summary>
        /// ["<c>precision</c>"] Precision
        /// </summary>
        [JsonPropertyName("precision")]
        public int Precision { get; set; }
        /// <summary>
        /// ["<c>precision_display</c>"] Display precision
        /// </summary>
        [JsonPropertyName("precision_display")]
        public int DisplayPrecision { get; set; }
        /// <summary>
        /// ["<c>borrowable</c>"] Borrowable
        /// </summary>
        [JsonPropertyName("borrowable")]
        public bool Borrowable { get; set; }
        /// <summary>
        /// ["<c>collateral_value</c>"] Collateral value
        /// </summary>
        [JsonPropertyName("collateral_value")]
        public decimal? CollateralValue { get; set; }
        /// <summary>
        /// ["<c>margin_rate</c>"] Margin rate
        /// </summary>
        [JsonPropertyName("margin_rate")]
        public decimal? MarginRate { get; set; }
        /// <summary>
        /// ["<c>multiplier</c>"] Tokenized asset multiplier
        /// </summary>
        [JsonPropertyName("multiplier")]
        public decimal? Multiplier { get; set; }
        /// <summary>
        /// ["<c>class</c>"] Asset class
        /// </summary>
        [JsonPropertyName("class")]
        public string? Class { get; set; }
    }

    /// <summary>
    /// Pair update
    /// </summary>
    public record KrakenUnifiedPairUpdate
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>base</c>"] Base
        /// </summary>
        [JsonPropertyName("base")]
        public string Base { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>quote</c>"] Quote
        /// </summary>
        [JsonPropertyName("quote")]
        public string Quote { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>status</c>"] Status
        /// </summary>
        [JsonPropertyName("status")]
        public SymbolStatus Status { get; set; }
        /// <summary>
        /// ["<c>price_precision</c>"] Price precision
        /// </summary>
        [JsonPropertyName("price_precision")]
        public int PricePrecision { get; set; }
        /// <summary>
        /// ["<c>qty_precision</c>"] Quantity precision
        /// </summary>
        [JsonPropertyName("qty_precision")]
        public int QuantityPrecision { get; set; }
        /// <summary>
        /// ["<c>qty_min</c>"] Min order quantity
        /// </summary>
        [JsonPropertyName("qty_min")]
        public decimal MinQuantity { get; set; }
        /// <summary>
        /// ["<c>cost_min</c>"] Min notional/cost
        /// </summary>
        [JsonPropertyName("cost_min")]
        public decimal? MinNotional { get; set; }
        /// <summary>
        /// ["<c>qty_increment</c>"] Quantity step
        /// </summary>
        [JsonPropertyName("qty_increment")]
        public decimal QuantityIncrement { get; set; }
        /// <summary>
        /// ["<c>price_increment</c>"] Price increment
        /// </summary>
        [JsonPropertyName("price_increment")]
        public decimal PriceIncrement { get; set; }
        /// <summary>
        /// ["<c>marginable</c>"] Whether the pair can be traded on margin.
        /// </summary>
        [JsonPropertyName("marginable")]
        public bool? Marginable { get; set; }
        /// <summary>
        /// ["<c>has_index</c>"] Whether the pair has an index available for example stop-loss triggers.
        /// </summary>
        [JsonPropertyName("has_index")]
        public bool? HasIndex { get; set; }
        /// <summary>
        /// ["<c>margin_initial</c>"] Initial margin requirement (in percent).
        /// </summary>
        [JsonPropertyName("margin_initial")]
        public decimal? InitialMargin { get; set; }
        /// <summary>
        /// ["<c>position_limit_long</c>"] Limit for long positions.
        /// </summary>
        [JsonPropertyName("position_limit_long")]
        public int? LongPositionLimit { get; set; }
        /// <summary>
        /// ["<c>position_limit_short</c>"] Limit for short positions.
        /// </summary>
        [JsonPropertyName("position_limit_short")]
        public int? ShortPositionLimit { get; set; }
    }
}
