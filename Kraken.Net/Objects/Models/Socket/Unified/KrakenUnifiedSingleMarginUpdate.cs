namespace Kraken.Net.Objects.Models;

/// <summary>
/// Wallet update info
/// </summary>
public record KrakenUnifiedSingleMarginUpdate
{
    /// <summary>
    /// ["<c>time</c>"] Timestamp
    /// </summary>
    [JsonPropertyName("time")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>wallets</c>"] Wallets
    /// </summary>
    [JsonPropertyName("wallets")]
    public KrakenUnifiedSingleMarginUpdateWallet[] Wallets { get; set; } = [];
}

/// <summary>
/// Wallet info
/// </summary>
public record KrakenUnifiedSingleMarginUpdateWallet
{
    /// <summary>
    /// ["<c>base_currency</c>"] Base asset
    /// </summary>
    [JsonPropertyName("base_currency")]
    public string BaseAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quote_currency</c>"] Quote asset
    /// </summary>
    [JsonPropertyName("quote_currency")]
    public string QuoteAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>unit</c>"] Unit
    /// </summary>
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>balance</c>"] Balance
    /// </summary>
    [JsonPropertyName("balance")]
    public decimal Balance { get; set; }
    /// <summary>
    /// ["<c>portfolio_value</c>"] Portfolio value
    /// </summary>
    [JsonPropertyName("portfolio_value")]
    public decimal PortfolioValue { get; set; }
    /// <summary>
    /// ["<c>initial_margin</c>"] Initial margin
    /// </summary>
    [JsonPropertyName("initial_margin")]
    public decimal InitialMargin { get; set; }
    /// <summary>
    /// ["<c>maintenance_margin</c>"] Maintenance margin
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal MaintenanceMargin { get; set; }
    /// <summary>
    /// ["<c>available</c>"] Available
    /// </summary>
    [JsonPropertyName("available")]
    public decimal Available { get; set; }
    /// <summary>
    /// ["<c>unrealized_funding</c>"] Unrealized funding
    /// </summary>
    [JsonPropertyName("unrealized_funding")]
    public decimal UnrealizedFunding { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal Pnl { get; set; }
}

