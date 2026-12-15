using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Trade type filter
    /// </summary>
    [JsonConverter(typeof(EnumConverter<TradeTypeFilter>))]
    public enum TradeTypeFilter
    {
        /// <summary>
        /// ["<c>all</c>"] All
        /// </summary>
        [Map("all")]
        All,
        /// <summary>
        /// ["<c>any position</c>"] Any position
        /// </summary>
        [Map("any position")]
        AnyPosition,
        /// <summary>
        /// ["<c>closed position</c>"] Closed position
        /// </summary>
        [Map("closed position")]
        ClosedPosition,
        /// <summary>
        /// ["<c>closing position</c>"] Closing position
        /// </summary>
        [Map("closing position")]
        ClosingPosition,
        /// <summary>
        /// ["<c>no position</c>"] No position
        /// </summary>
        [Map("no position")]
        NoPosition
    }
}
