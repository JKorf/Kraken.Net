namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified balance update
    /// </summary>
    public record KrakenUnifiedBalanceSnapshot
    {
        /// <summary>
        /// ["<c>asset</c>"] Asset
        /// </summary>
        [JsonPropertyName("asset")]
        public string Asset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>balance</c>"] Balance
        /// </summary>
        [JsonPropertyName("balance")]
        public decimal Balance { get; set; }

        /// <summary>
        /// ["<c>wallets</c>"] Wallets
        /// </summary>
        [JsonPropertyName("wallets")]
        public KrakenUnifiedBalanceWalletUpdate[] Wallets { get; set; } = [];
    }

    /// <summary>
    /// Unified balance update
    /// </summary>
    public record KrakenUnifiedBalanceWalletUpdate
    {
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>balance</c>"] Balance
        /// </summary>
        [JsonPropertyName("balance")]
        public decimal Balance { get; set; }
    }
}
