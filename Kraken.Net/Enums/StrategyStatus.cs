using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Trading strategy status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<StrategyStatus>))]
    public enum StrategyStatus
    {
        /// <summary>
        /// ["<c>pending</c>"] Pending
        /// </summary>
        [Map("pending")]
        Pending,
        /// <summary>
        /// ["<c>open</c>"] Open
        /// </summary>
        [Map("open")]
        Open,
        /// <summary>
        /// ["<c>closed</c>"] Closed
        /// </summary>
        [Map("closed")]
        Closed,
        /// <summary>
        /// ["<c>expired</c>"] Expired
        /// </summary>
        [Map("expired")]
        Expired,
        /// <summary>
        /// ["<c>cancelled</c>"] Canceled
        /// </summary>
        [Map("cancelled")]
        Canceled
    }
}
