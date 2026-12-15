namespace Kraken.Net.Objects.Models;

/// <summary>
/// Position update
/// </summary>
public record KrakenUnifiedPositionsUpdate
{
    /// <summary>
    /// ["<c>time</c>"] Time
    /// </summary>
    [JsonPropertyName("time")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>futures</c>"] Futures
    /// </summary>
    [JsonPropertyName("futures")]
    public KrakenUnifiedPositionsUpdateFuture[] Futures { get; set; } = [];
    /// <summary>
    /// ["<c>options</c>"] Options
    /// </summary>
    [JsonPropertyName("options")]
    public KrakenUnifiedPositionsUpdateOption[] Options { get; set; } = [];
}

/// <summary>
/// Futures position update
/// </summary>
public record KrakenUnifiedPositionsUpdateFuture
{
    /// <summary>
    /// ["<c>tradeable</c>"] Symbol
    /// </summary>
    [JsonPropertyName("tradeable")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>size</c>"] Quantity
    /// </summary>
    [JsonPropertyName("size")]
    public decimal? Quantity { get; set; }
    /// <summary>
    /// ["<c>entry_price</c>"] Average entry price
    /// </summary>
    [JsonPropertyName("entry_price")]
    public decimal? EntryPrice { get; set; }
    /// <summary>
    /// ["<c>mark_price</c>"] Mark price
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>index_price</c>"] Index price
    /// </summary>
    [JsonPropertyName("index_price")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>fill_time</c>"] Fill time
    /// </summary>
    [JsonPropertyName("fill_time")]
    public DateTime FillTime { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal? Pnl { get; set; }
    /// <summary>
    /// ["<c>initial_margin</c>"] Initial margin
    /// </summary>
    [JsonPropertyName("initial_margin")]
    public decimal? InitialMargin { get; set; }
    /// <summary>
    /// ["<c>initial_margin_with_orders</c>"] Initial margin with orders
    /// </summary>
    [JsonPropertyName("initial_margin_with_orders")]
    public decimal? InitialMarginWithOrders { get; set; }
    /// <summary>
    /// ["<c>maintenance_margin</c>"] Maintenance margin
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal? MaintenanceMargin { get; set; }
    /// <summary>
    /// ["<c>unrealized_funding</c>"] Unrealized funding
    /// </summary>
    [JsonPropertyName("unrealized_funding")]
    public decimal? UnrealizedFunding { get; set; }
    /// <summary>
    /// ["<c>liquidation_threshold</c>"] Liquidation threshold
    /// </summary>
    [JsonPropertyName("liquidation_threshold")]
    public decimal? LiquidationThreshold { get; set; }
    /// <summary>
    /// ["<c>effective_leverage</c>"] Effective leverage
    /// </summary>
    [JsonPropertyName("effective_leverage")]
    public decimal? EffectiveLeverage { get; set; }
    /// <summary>
    /// ["<c>return_on_equity</c>"] Return on equity
    /// </summary>
    [JsonPropertyName("return_on_equity")]
    public decimal? ReturnOnEquity { get; set; }
    /// <summary>
    /// ["<c>max_fixed_leverage</c>"] Max fixed leverage
    /// </summary>
    [JsonPropertyName("max_fixed_leverage")]
    public decimal? MaxFixedLeverage { get; set; }
    /// <summary>
    /// ["<c>pnl_currency</c>"] Profit and loss asset
    /// </summary>
    [JsonPropertyName("pnl_currency")]
    public string PnlAsset { get; set; } = string.Empty;
}

/// <summary>
/// Option position update
/// </summary>
public record KrakenUnifiedPositionsUpdateOption
{
    /// <summary>
    /// ["<c>tradeable</c>"] Symbol
    /// </summary>
    [JsonPropertyName("tradeable")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>size</c>"] Quantity
    /// </summary>
    [JsonPropertyName("size")]
    public decimal? Quantity { get; set; }
    /// <summary>
    /// ["<c>entry_price</c>"] Average entry price
    /// </summary>
    [JsonPropertyName("entry_price")]
    public decimal? EntryPrice { get; set; }
    /// <summary>
    /// ["<c>mark_price</c>"] Mark price
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>index_price</c>"] Index price
    /// </summary>
    [JsonPropertyName("index_price")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>fill_time</c>"] Fill time
    /// </summary>
    [JsonPropertyName("fill_time")]
    public DateTime FillTime { get; set; }
    /// <summary>
    /// ["<c>pnl</c>"] Profit and loss
    /// </summary>
    [JsonPropertyName("pnl")]
    public decimal? Pnl { get; set; }
    /// <summary>
    /// ["<c>iv</c>"] Implied volatillity
    /// </summary>
    [JsonPropertyName("iv")]
    public decimal? Iv { get; set; }
    /// <summary>
    /// ["<c>delta</c>"] Delta
    /// </summary>
    [JsonPropertyName("delta")]
    public decimal? Delta { get; set; }
    /// <summary>
    /// ["<c>gamma</c>"] Gamma
    /// </summary>
    [JsonPropertyName("gamma")]
    public decimal? Gamma { get; set; }
    /// <summary>
    /// ["<c>vega</c>"] Vega
    /// </summary>
    [JsonPropertyName("vega")]
    public decimal? Vega { get; set; }
    /// <summary>
    /// ["<c>theta</c>"] Theta
    /// </summary>
    [JsonPropertyName("theta")]
    public decimal? Theta { get; set; }
    /// <summary>
    /// ["<c>rho</c>"] Rho
    /// </summary>
    [JsonPropertyName("rho")]
    public decimal? Rho { get; set; }
}

