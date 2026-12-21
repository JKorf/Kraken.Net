using Kraken.Net.Enums;

namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Kraken user trade update
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedUserTradeUpdate : KrakenUnifiedOrderUpdate
    {
        /// <summary>
        /// ["<c>exec_id</c>"] Id of the execution this update is for
        /// </summary>
        [JsonPropertyName("exec_id")]
        public string? ExecutionId { get; set; }
        /// <summary>
        /// ["<c>trade_id</c>"] Id of the trade this update is for
        /// </summary>
        [JsonPropertyName("trade_id")]
        public long? LastTradeId { get; set; }
        /// <summary>
        /// ["<c>last_qty</c>"] Quantity of the trade this update is for
        /// </summary>
        [JsonPropertyName("last_qty")]
        public decimal? LastTradeQuantity { get; set; }
        /// <summary>
        /// ["<c>last_price</c>"] Price of the trade this update is for
        /// </summary>
        [JsonPropertyName("last_price")]
        public decimal? LastTradePrice { get; set; }
        /// <summary>
        /// ["<c>cost</c>"] Value of the trade this update is for
        /// </summary>
        [JsonPropertyName("cost")]
        public decimal? LastTradeValue { get; set; }
        /// <summary>
        /// ["<c>liquidity_ind</c>"] Trade role of the trade this update is for, maker or taker
        /// </summary>
        [JsonPropertyName("liquidity_ind")]
        public TradeType? LastTradeRole { get; set; }
        /// <summary>
        /// ["<c>fees</c>"] Fees paid
        /// </summary>
        [JsonPropertyName("fees")]
        public KrakenOrderUpdateFee[]? Fees { get; set; }
    }
}
