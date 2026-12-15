using Kraken.Net.Enums;

namespace Kraken.Net.Objects.Internal
{
    internal class KrakenSocketUnifiedRequest
    {
        [JsonPropertyName("channel")]
        public string Channel { get; set; } = string.Empty;
        [JsonPropertyName("symbol"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string[]? Symbol { get; set; }
        [JsonPropertyName("asset_class"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public SymbolClass? Class { get; set; }
        [JsonPropertyName("depth"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Depth { get; set; }
        [JsonPropertyName("tick_type"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public TickType? TickType { get; set; }
        [JsonPropertyName("interval"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Interval { get; set; }
        [JsonPropertyName("snapshot"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Snapshot { get; set; }
        [JsonPropertyName("token"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string? Token { get; set; }

        [JsonPropertyName("snap_orders"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? SnapshotOrders { get; set; }
        [JsonPropertyName("snap_trades"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? SnapshotTrades { get; set; }
        [JsonPropertyName("order_status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? OrderStatus { get; set; }
        [JsonPropertyName("with_margin"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? WithMargin { get; set; }
    }
}
