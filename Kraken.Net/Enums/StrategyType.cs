using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Algorithmic trading strategy type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<StrategyType>))]
    public enum StrategyType
    {
        /// <summary>
        /// ["<c>twap</c>"] Time-weighted average price
        /// </summary>
        [Map("twap")]
        Twap
    }
}
