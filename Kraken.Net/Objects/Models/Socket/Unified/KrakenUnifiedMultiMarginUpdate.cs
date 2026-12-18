namespace Kraken.Net.Objects.Models;

/// <summary>
/// Margin update
/// </summary>
public record KrakenUnifiedMultiMarginUpdate
{
    /// <summary>
    /// ["<c>time</c>"] Timestamp
    /// </summary>
    [JsonPropertyName("time")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>balance_value</c>"] Balance value
    /// </summary>
    [JsonPropertyName("balance_value")]
    public decimal BalanceValue { get; set; }
    /// <summary>
    /// ["<c>portfolio_value</c>"] Portfolio value
    /// </summary>
    [JsonPropertyName("portfolio_value")]
    public decimal PortfolioValue { get; set; }
    /// <summary>
    /// ["<c>collateral_value</c>"] Collateral value
    /// </summary>
    [JsonPropertyName("collateral_value")]
    public decimal CollateralValue { get; set; }
    /// <summary>
    /// ["<c>initial_margin</c>"] Initial margin
    /// </summary>
    [JsonPropertyName("initial_margin")]
    public decimal InitialMargin { get; set; }
    /// <summary>
    /// ["<c>initial_margin_without_orders</c>"] Initial margin without orders
    /// </summary>
    [JsonPropertyName("initial_margin_without_orders")]
    public decimal InitialMarginWithoutOrders { get; set; }
    /// <summary>
    /// ["<c>maintenance_margin</c>"] Maintenance margin
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal MaintenanceMargin { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal Pnl { get; set; }
    /// <summary>
    /// ["<c>unrealized_funding</c>"] Unrealized funding
    /// </summary>
    [JsonPropertyName("unrealized_funding")]
    public decimal UnrealizedFunding { get; set; }
    /// <summary>
    /// ["<c>total_unrealized</c>"] Total unrealized
    /// </summary>
    [JsonPropertyName("total_unrealized")]
    public decimal TotalUnrealized { get; set; }
    /// <summary>
    /// ["<c>total_unrealized_as_margin</c>"] Total unrealized as margin
    /// </summary>
    [JsonPropertyName("total_unrealized_as_margin")]
    public decimal TotalUnrealizedAsMargin { get; set; }
    /// <summary>
    /// ["<c>margin_equity</c>"] Margin equity
    /// </summary>
    [JsonPropertyName("margin_equity")]
    public decimal MarginEquity { get; set; }
    /// <summary>
    /// ["<c>available_margin</c>"] Available margin
    /// </summary>
    [JsonPropertyName("available_margin")]
    public decimal AvailableMargin { get; set; }
    /// <summary>
    /// ["<c>cross</c>"] Cross margin info
    /// </summary>
    [JsonPropertyName("cross")]
    public KrakenUnifiedMarginCross Cross { get; set; } = null!;
    /// <summary>
    /// ["<c>isolated</c>"] Isolated margin info
    /// </summary>
    [JsonPropertyName("isolated")]
    public KrakenUnifiedMarginIsolated[] Isolated { get; set; } = [];
}

/// <summary>
/// 
/// </summary>
public record KrakenUnifiedMarginCross
{
    /// <summary>
    /// ["<c>balance_value</c>"] Balance value
    /// </summary>
    [JsonPropertyName("balance_value")]
    public decimal BalanceValue { get; set; }
    /// <summary>
    /// ["<c>portfolio_value</c>"] Portfolio value
    /// </summary>
    [JsonPropertyName("portfolio_value")]
    public decimal PortfolioValue { get; set; }
    /// <summary>
    /// ["<c>collateral_value</c>"] Collateral value
    /// </summary>
    [JsonPropertyName("collateral_value")]
    public decimal CollateralValue { get; set; }
    /// <summary>
    /// ["<c>initial_margin</c>"] Initial margin
    /// </summary>
    [JsonPropertyName("initial_margin")]
    public decimal InitialMargin { get; set; }
    /// <summary>
    /// ["<c>initial_margin_without_orders</c>"] Initial margin without orders
    /// </summary>
    [JsonPropertyName("initial_margin_without_orders")]
    public decimal InitialMarginWithoutOrders { get; set; }
    /// <summary>
    /// ["<c>maintenance_margin</c>"] Maintenance margin
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal MaintenanceMargin { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal Pnl { get; set; }
    /// <summary>
    /// ["<c>unrealized_funding</c>"] Unrealized funding
    /// </summary>
    [JsonPropertyName("unrealized_funding")]
    public decimal UnrealizedFunding { get; set; }
    /// <summary>
    /// ["<c>total_unrealized</c>"] Total unrealized
    /// </summary>
    [JsonPropertyName("total_unrealized")]
    public decimal TotalUnrealized { get; set; }
    /// <summary>
    /// ["<c>total_unrealized_as_margin</c>"] Total unrealized as margin
    /// </summary>
    [JsonPropertyName("total_unrealized_as_margin")]
    public decimal TotalUnrealizedAsMargin { get; set; }
    /// <summary>
    /// ["<c>margin_equity</c>"] Margin equity
    /// </summary>
    [JsonPropertyName("margin_equity")]
    public decimal MarginEquity { get; set; }
    /// <summary>
    /// ["<c>available_margin</c>"] Available margin
    /// </summary>
    [JsonPropertyName("available_margin")]
    public decimal AvailableMargin { get; set; }
    /// <summary>
    /// ["<c>effective_leverage</c>"] Effective leverage
    /// </summary>
    [JsonPropertyName("effective_leverage")]
    public decimal EffectiveLeverage { get; set; }
}

/// <summary>
/// 
/// </summary>
public record KrakenUnifiedMarginIsolated
{
    /// <summary>
    /// ["<c>tradeable</c>"] Symbol
    /// </summary>
    [JsonPropertyName("tradeable")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>initial_margin</c>"] Initial margin
    /// </summary>
    [JsonPropertyName("initial_margin")]
    public decimal InitialMargin { get; set; }
    /// <summary>
    /// ["<c>initial_margin_without_orders</c>"] Initial margin without orders
    /// </summary>
    [JsonPropertyName("initial_margin_without_orders")]
    public decimal InitialMarginWithoutOrders { get; set; }
    /// <summary>
    /// ["<c>maintenance_margin</c>"] Maintenance margin
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal MaintenanceMargin { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal Pnl { get; set; }
    /// <summary>
    /// ["<c>unrealized_funding</c>"] Unrealized funding
    /// </summary>
    [JsonPropertyName("unrealized_funding")]
    public decimal UnrealizedFunding { get; set; }
    /// <summary>
    /// ["<c>total_unrealized</c>"] Total unrealized
    /// </summary>
    [JsonPropertyName("total_unrealized")]
    public decimal TotalUnrealized { get; set; }
    /// <summary>
    /// ["<c>total_unrealized_as_margin</c>"] Total unrealized as margin
    /// </summary>
    [JsonPropertyName("total_unrealized_as_margin")]
    public decimal TotalUnrealizedAsMargin { get; set; }
}

