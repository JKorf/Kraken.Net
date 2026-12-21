using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.TokenManagement;
using Kraken.Net.Enums;
using Kraken.Net.Interfaces.Clients.UnifiedApi;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets.Queries.Unified;
using Kraken.Net.Objects.Sockets.Subscriptions.Unified;

namespace Kraken.Net.Clients.UnifiedApi
{
    /// <inheritdoc />
    internal partial class KrakenSocketClientUnifiedApiTrading : IKrakenSocketClientUnifiedApiTrading
    {
        #region fields

        private readonly KrakenSocketClientUnifiedApi _client;
        private readonly ILogger _logger;
        #endregion

        #region ctor

        internal KrakenSocketClientUnifiedApiTrading(ILogger logger, KrakenSocketClientUnifiedApi client) 
        {
            _logger = logger;
            _client = client;
        }
        #endregion

        #region Place Order 

        public async Task<QueryResult<KrakenUnifiedOrderId>> PlaceOrderAsync(
            SymbolClass symbolClass,
            string symbol,
            OrderSide side,
            OrderType type,
            decimal quantity,
            decimal? price = null,
            PriceType? priceType = null,
            TimeInForce? timeInForce = null,
            bool? margin = null,
            bool? postOnly = null,
            bool? reduceOnly = null,
            decimal? displayQuantity = null,
            FeePreference? feePreference = null,
            SelfTradePreventionType? stpType = null,
            decimal? quoteQuantity = null,
            bool? validate = null,
            string? senderSubId = null,
            DateTime? effectiveTime = null,
            DateTime? expireTime = null,
            DateTime? deadLine = null,
            string? clientOrderId = null,
            decimal? triggerPrice = null,
            PriceType? triggerPriceType = null,
            Trigger? triggerType = null,
            OrderType? conditionalOrderType = null,
            decimal? conditionalTriggerPrice = null,
            decimal? conditionalLimitPrice = null,
            Trigger? conditionalLimitPriceType = null,
            PriceType? conditionalTriggerPriceType = null,
            CancellationToken ct = default
            )
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", symbolClass);
            parameters.Add("symbol", symbol);
            parameters.Add("side", side);
            parameters.Add("order_type", type);
            parameters.Add("order_qty", quantity);
            parameters.Add("limit_price", price);
            parameters.Add("limit_price_type", priceType);
            parameters.Add("time_in_force", EnumConverter.GetString(timeInForce)?.ToLower(CultureInfo.InvariantCulture));
            parameters.Add("margin", margin);
            parameters.Add("post_only", postOnly);
            parameters.Add("reduce_only", reduceOnly);
            parameters.Add("effective_time", effectiveTime);
            parameters.Add("expire_time", expireTime);
            parameters.Add("dead_line", deadLine);
            parameters.Add("cl_ord_id", clientOrderId);
            parameters.Add("display_qty", displayQuantity);
            parameters.Add("fee_preference", feePreference);
            parameters.Add("stp_type", stpType);
            parameters.Add("cash_order_qty", quoteQuantity);
            parameters.Add("validate", validate);
            parameters.Add("sender_sub_id", senderSubId);
            if (LibraryHelpers.TryGetClientReference(() => _client.ClientOptions.BrokerId, "Kraken", null, out var brokerId))
                parameters.Add("broker", brokerId);

            parameters.Add("token", lease.Token.Token);
            if (triggerPrice != null)
            {
                var triggerParameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
                triggerParameters.Add("reference", triggerType);
                triggerParameters.Add("price", triggerPrice);
                triggerParameters.Add("price_type", triggerPriceType);
                parameters.Add("triggers", triggerParameters);
            }

            if (conditionalTriggerPrice != null)
            {
                var conditionalParameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
                conditionalParameters.Add("order_type", conditionalOrderType);
                conditionalParameters.Add("trigger_price", conditionalTriggerPrice);
                conditionalParameters.Add("limit_price", conditionalLimitPrice);
                conditionalParameters.Add("limit_price_type", conditionalLimitPriceType);
                conditionalParameters.Add("trigger_price_type", conditionalTriggerPriceType);
                parameters.Add("conditional", conditionalParameters);
            }

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "add_order",
                Parameters = parameters
            };

            var query = new KrakenUnifiedQuery<KrakenUnifiedOrderId>(_client, queryRequest, true);
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, result.Error);
                        
            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion

        #region Cancel Order 

        public async Task<QueryResult<KrakenUnifiedOrderId>> CancelOrderAsync(
            SymbolClass symbolClass,
            IEnumerable<string>? orderIds = null,
            IEnumerable<string>? clientOrderIds = null,
            CancellationToken ct = default
            )
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", symbolClass);
            parameters.AddArray("order_id", orderIds);
            parameters.AddArray("cl_ord_id", clientOrderIds);
            parameters.Add("token", lease.Token.Token);

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "cancel_order",
                Parameters = parameters
            };

#warning check multiple responses
            var requiredResponses = Math.Max((orderIds?.Count() ?? 0) + (clientOrderIds?.Count() ?? 0), 1);
            var query = new KrakenUnifiedQuery<KrakenUnifiedOrderId>(_client, queryRequest, true)
            {
                RequiredResponses = requiredResponses
            };
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, result.Error);

            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion

        #region Edit Order 

        public async Task<QueryResult<KrakenUnifiedOrderId>> EditOrderAsync(
            SymbolClass symbolClass,
            string? orderId,
            string? clientOrderId,
            decimal? quantity = null,
            decimal? displayQuantity = null,
            decimal? price = null,
            PriceType? priceType = null,
            bool? postOnly = null,
            decimal? triggerPrice = null,
            PriceType? triggerPriceType = null,
            DateTime? deadLine = null,
            string? symbol = null,
            CancellationToken ct = default
            )
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", symbolClass);
            parameters.Add("order_id", orderId);
            parameters.Add("symbol", symbol);
            parameters.Add("order_qty", quantity);
            parameters.Add("limit_price", price);
            parameters.Add("limit_price_type", priceType);
            parameters.Add("post_only", postOnly);
            parameters.Add("dead_line", deadLine);
            parameters.Add("cl_ord_id", clientOrderId);
            parameters.Add("display_qty", displayQuantity);
            parameters.Add("trigger_price", triggerPrice);
            parameters.Add("trigger_price_type", triggerPriceType);
            parameters.Add("token", lease.Token.Token);

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "amend_order",
                Parameters = parameters
            };

            var query = new KrakenUnifiedQuery<KrakenUnifiedOrderId>(_client, queryRequest, true);
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedOrderId>(_client.Exchange, result.Error);

            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion

        #region Cancel All

        public async Task<QueryResult<KrakenUnifiedCancelResult>> CancelAllOrdersAsync(
            SymbolClass symbolClass,
            CancellationToken ct = default
            )
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedCancelResult>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", symbolClass);
            parameters.Add("token", lease.Token.Token);

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "cancel_all",
                Parameters = parameters
            };

            var query = new KrakenUnifiedQuery<KrakenUnifiedCancelResult>(_client, queryRequest, true);
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedCancelResult>(_client.Exchange, result.Error);

            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion


        #region Cancel All

        public async Task<QueryResult<KrakenUnifiedCancelAfterResult>> CancelAllOrdersAfterAsync(
            SymbolClass symbolClass,
            TimeSpan timeSpan,
            CancellationToken ct = default
            )
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedCancelAfterResult>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", symbolClass);
            parameters.Add("timeout", (int)timeSpan.TotalSeconds);
            parameters.Add("token", lease.Token.Token);

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "cancel_all_orders_after",
                Parameters = parameters
            };

            var query = new KrakenUnifiedQuery<KrakenUnifiedCancelAfterResult>(_client, queryRequest, true);
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedCancelAfterResult>(_client.Exchange, result.Error);

            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion

        #region Set Preference

        /// <inheritdoc />
        public async Task<QueryResult<KrakenUnifiedPreferenceResult>> SetLeverageAsync(
            string symbol,
            decimal? maxLeverage,
            CancellationToken ct = default)
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return QueryResult.Fail<KrakenUnifiedPreferenceResult>(_client.Exchange, leaseResult.Error);

            var lease = leaseResult.Data;
            await using var _ = lease.ConfigureAwait(false);
            var parameters = new Parameters(KrakenExchange._unifiedSocketSerializationSettings);
            parameters.Add("asset_class", SymbolClass.Derivatives);
            parameters.Add("leverage_mode", new KrakenUnifiedLeverageMode { Symbol = symbol, MaxLeverage = maxLeverage });
            parameters.Add("token", lease.Token.Token);

            var queryRequest = new KrakenUnifiedSocketRequest
            {
                RequestId = ExchangeHelpers.NextId(),
                Method = "set_preference",
                Parameters = parameters
            };

            var query = new KrakenUnifiedQuery<KrakenUnifiedPreferenceResult>(_client, queryRequest, true);
            var result = await _client.QueryInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), query, ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<KrakenUnifiedPreferenceResult>(_client.Exchange, result.Error);

            return QueryResult.Ok(result, result.Data.Result);
        }

        #endregion

        #region Orders

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedOrderUpdate[]>> orderHandler,
            Action<DataEvent<KrakenUnifiedUserTradeUpdate[]>> userTradeHandler,
            bool? tradeSnapshot = null,
            bool? orderSnapshot = null,
            bool? allStatusUpdates = null,
            CancellationToken ct = default)
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, leaseResult.Error);

            var subscription = new KrakenUnifiedOrderSubscription(
                _logger,
                _client,
                symbolClass,
                tradeSnapshot,
                orderSnapshot,
                allStatusUpdates,
                orderHandler,
                userTradeHandler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Positions

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedPositionsUpdate>> handler,
            bool? snapshot = null,
            bool? withMargin = null,
            CancellationToken ct = default)
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, leaseResult.Error);

            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "positions",
                Class = symbolClass,
                Snapshot = snapshot,
                WithMargin = withMargin
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedPositionsUpdate>(
                _logger,
                _client,
                subRequest,
                x => x.Data.Timestamp,
                null,
                true,
                handler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
