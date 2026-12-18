namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Unified RFQ update
    /// </summary>
    public record KrakenUnifiedRfqUpdate
    {
        /// <summary>
        /// ["<c>rfq_id</c>"] RFQ id
        /// </summary>
        [JsonPropertyName("rfq_id")]
        public string RfqId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>legs</c>"] Legs
        /// </summary>
        [JsonPropertyName("legs")]
        public KrakenUnifiedRfqLeg[] Legs { get; set; } = [];
        /// <summary>
        /// ["<c>expiry</c>"] Expiry
        /// </summary>
        [JsonPropertyName("expiry")]
        public DateTime Expiry { get; set; }
        /// <summary>
        /// ["<c>status</c>"] Status
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// RFQ leg
    /// </summary>
    public record KrakenUnifiedRfqLeg
    {
        /// <summary>
        /// ["<c>size</c>"] Quantity
        /// </summary>
        [JsonPropertyName("size")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
    }
}
