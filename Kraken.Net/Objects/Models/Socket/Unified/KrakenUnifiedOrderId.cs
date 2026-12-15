namespace Kraken.Net.Objects.Models.Socket.Unified
{
    /// <summary>
    /// Order result
    /// </summary>
    [SerializationModel]
    public record KrakenUnifiedOrderId
    {
        /// <summary>
        /// ["<c>order_id</c>"] Order id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>cl_ord_id</c>"] Order id
        /// </summary>
        [JsonPropertyName("cl_ord_id")]
        public string? ClientOrderId { get; set; }
    }
}
