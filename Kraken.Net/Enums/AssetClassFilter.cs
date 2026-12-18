using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Asset class filter
    /// </summary>
    [JsonConverter(typeof(EnumConverter<AssetClassFilter>))]
    public enum AssetClassFilter
    {
        /// <summary>
        /// ["<c>forex</c>"] Forex
        /// </summary>
        [Map("forex")]
        Forex,
        /// <summary>
        /// ["<c>equity_pair</c>"] Equity pair
        /// </summary>
        [Map("equity_pair")]
        EquityPair,
        /// <summary>
        /// ["<c>futures_contract</c>"] Futures contract
        /// </summary>
        [Map("futures_contract")]
        FuturesContract,
        /// <summary>
        /// ["<c>synthetic_pair</c>"] Synthetic pair
        /// </summary>
        [Map("synthetic_pair")]
        SyntheticPair,
        /// <summary>
        /// ["<c>external_pair</c>"] External pair
        /// </summary>
        [Map("external_pair")]
        ExternalPair
    }
}
