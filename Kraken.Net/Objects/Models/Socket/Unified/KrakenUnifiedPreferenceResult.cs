namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Preferences confirmed by Kraken for the authenticated account
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedPreferenceResult
    {
        /// <summary>
        /// ["<c>leverage_mode</c>"] Accepted derivatives leverage preference
        /// </summary>
        [JsonPropertyName("leverage_mode")]
        public KrakenUnifiedLeverageMode LeverageMode { get; set; } = default!;
    }
}
