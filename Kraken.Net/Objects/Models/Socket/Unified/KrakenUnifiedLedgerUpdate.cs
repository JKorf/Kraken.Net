using Kraken.Net.Enums;

namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified balance update
    /// </summary>
    public record KrakenUnifiedLedgerUpdate
    {
        /// <summary>
        /// ["<c>ledger_id</c>"] Ledger id
        /// </summary>
        [JsonPropertyName("ledger_id")]
        public string LedgerId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public LedgerEntryType Type { get; set; }
        /// <summary>
        /// ["<c>asset</c>"] Asset
        /// </summary>
        [JsonPropertyName("asset")]
        public string Asset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>asset_class</c>"] Class
        /// </summary>
        [JsonPropertyName("asset_class")]
        public SymbolClass Class { get; set; }
        /// <summary>
        /// ["<c>wallet_type</c>"] Wallet type
        /// </summary>
        [JsonPropertyName("wallet_type")]
        public WalletType WalletType { get; set; }
        /// <summary>
        /// ["<c>wallet_id</c>"] Wallet id
        /// </summary>
        [JsonPropertyName("wallet_id")]
        public string WalletId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>fee</c>"] Fee
        /// </summary>
        [JsonPropertyName("fee")]
        public decimal Fee { get; set; }
        /// <summary>
        /// ["<c>balance</c>"] Balance
        /// </summary>
        [JsonPropertyName("balance")]
        public decimal Balance { get; set; }
        /// <summary>
        /// ["<c>old_average_entry_price</c>"] Old average entry price
        /// </summary>
        [JsonPropertyName("old_average_entry_price")]
        public decimal? OldAverageEntryPrice { get; set; }
        /// <summary>
        /// ["<c>new_average_entry_price</c>"] New average entry price
        /// </summary>
        [JsonPropertyName("new_average_entry_price")]
        public decimal? NewAverageEntryPrice { get; set; }
        /// <summary>
        /// ["<c>trade_price</c>"] Trade price
        /// </summary>
        [JsonPropertyName("trade_price")]
        public decimal? TradePrice { get; set; }
        /// <summary>
        /// ["<c>mark_price</c>"] Mark price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }
        /// <summary>
        /// ["<c>realized_pnl</c>"] Realized profit and loss
        /// </summary>
        [JsonPropertyName("realized_pnl")]
        public decimal? RealizedPnl { get; set; }
        /// <summary>
        /// ["<c>realized_funding</c>"] Realized funding
        /// </summary>
        [JsonPropertyName("realized_funding")]
        public decimal? RealizedFunding { get; set; }
        /// <summary>
        /// ["<c>funding_rate</c>"] Funding rate
        /// </summary>
        [JsonPropertyName("funding_rate")]
        public decimal? FundingRate { get; set; }
        /// <summary>
        /// ["<c>conversion_spread_percentage</c>"] Conversion spread percentage
        /// </summary>
        [JsonPropertyName("conversion_spread_percentage")]
        public decimal? ConversionSpreadPercentage { get; set; }
        /// <summary>
        /// ["<c>event_uuid</c>"] Event Uuid
        /// </summary>
        [JsonPropertyName("event_uuid")]
        public string? EventUuid { get; set; }
    }

}
