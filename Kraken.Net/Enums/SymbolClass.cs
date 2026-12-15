using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Symbol class
    /// </summary>
    [JsonConverter(typeof(EnumConverter<SymbolClass>))]
    public enum SymbolClass
    {
        /// <summary>
        /// ["<c>spot</c>"] Spot
        /// </summary>
        [Map("spot")]
        Spot,
        /// <summary>
        /// ["<c>derivatives</c>"] Derivatives
        /// </summary>
        [Map("derivatives")]
        Derivatives
    }
}
