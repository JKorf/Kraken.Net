using CryptoExchange.Net.Attributes;

namespace Kraken.Net.Enums
{
    /// <summary>
    /// Rebase multiplier
    /// </summary>
    [JsonConverter(typeof(EnumConverter<RebaseMultiplier>))]
    public enum RebaseMultiplier
    {
        /// <summary>
        /// ["<c>rebased</c>"] Rebased
        /// </summary>
        [Map("rebased")]
        Rebased,
        /// <summary>
        /// ["<c>base</c>"] Base
        /// </summary>
        [Map("base")]
        Base,
    }
}
