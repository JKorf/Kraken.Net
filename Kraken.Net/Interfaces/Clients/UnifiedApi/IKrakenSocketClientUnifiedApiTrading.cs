using CryptoExchange.Net.Objects.Sockets;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Models.Socket.Unified;

namespace Kraken.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Unified websocket trading API
    /// </summary>
    public interface IKrakenSocketClientUnifiedApiTrading
    {
        /// <summary>
        /// Place a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/add_order" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="symbol">The symbol to trade</param>
        /// <param name="side">The side of the order</param>
        /// <param name="type">The type of the order</param>
        /// <param name="quantity">The quantity to trade</param>
        /// <param name="price">The price of the order</param>
        /// <param name="priceType">Price type</param>
        /// <param name="timeInForce">Time in force</param>
        /// <param name="margin">Margin</param>
        /// <param name="postOnly">Post only</param>
        /// <param name="reduceOnly">Reduce only</param>
        /// <param name="displayQuantity">Display quantity</param>
        /// <param name="feePreference">Fee preference</param>
        /// <param name="stpType">Self trade prevention type</param>
        /// <param name="quoteQuantity">Quantity in quote asset</param>
        /// <param name="validate">Validate</param>
        /// <param name="senderSubId">Sender sub ID</param>
        /// <param name="effectiveTime">Effective time</param>
        /// <param name="expireTime">Expire time</param>
        /// <param name="deadLine">Deadline</param>
        /// <param name="clientOrderId">Client order ID</param>
        /// <param name="triggerPrice">Trigger price</param>
        /// <param name="triggerPriceType">Trigger price type</param>
        /// <param name="triggerType">Trigger type</param>
        /// <param name="conditionalOrderType">Conditional order type</param>
        /// <param name="conditionalTriggerPrice">Conditional trigger price</param>
        /// <param name="conditionalLimitPrice">Conditional limit price</param>
        /// <param name="conditionalLimitPriceType">Conditional limit price type</param>
        /// <param name="conditionalTriggerPriceType">Conditional trigger price type</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedOrderId>> PlaceOrderAsync(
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
            );

        /// <summary>
        /// Cancel an open order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/cancel_order" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="orderIds">Ids of the orders to cancel</param>
        /// <param name="clientOrderIds">Client order ids of the orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedOrderId>> CancelOrderAsync(
            SymbolClass symbolClass,
            IEnumerable<string>? orderIds = null,
            IEnumerable<string>? clientOrderIds = null,
            CancellationToken ct = default
            );

        /// <summary>
        /// Edit an open order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/amend_order" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="orderId">Id of the order to edit. Either this or clientOrderId must be provided.</param>
        /// <param name="clientOrderId">Client order id of the order to edit. Either this or orderId must be provided.</param>
        /// <param name="quantity">New quantity of the order</param>
        /// <param name="displayQuantity">New display quantity of the order</param>
        /// <param name="price">New price of the order</param>
        /// <param name="priceType">New price type of the order</param>
        /// <param name="postOnly">Whether the order is post-only</param>
        /// <param name="triggerPrice">New trigger price of the order</param>
        /// <param name="triggerPriceType">New trigger price type of the order</param>
        /// <param name="deadLine">Deadline of the order</param>
        /// <param name="symbol">Symbol of the order (only required on amends for non-crypto pairs)</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedOrderId>> EditOrderAsync(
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
            );

        /// <summary>
        /// Cancel all orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/cancel_all" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedCancelResult>> CancelAllOrdersAsync(
            SymbolClass symbolClass,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel all orders after a certain time span. Use TimeSpan.Zero to cancel the timeout
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/cancel_after" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="timeSpan">Time span after which to cancel all orders, or TimeSpan.Zero to cancel the timeout</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedCancelAfterResult>> CancelAllOrdersAfterAsync(
           SymbolClass symbolClass,
           TimeSpan timeSpan,
           CancellationToken ct = default
           );

        /// <summary>
        /// Set the leverage preference for a derivatives market
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/set_preference" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbol">Derivatives market identifier</param>
        /// <param name="maxLeverage">Fixed leverage, or null to restore cross margin</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<KrakenUnifiedPreferenceResult>> SetLeverageAsync(
            string symbol,
            decimal? maxLeverage,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user order and trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/executions" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="orderHandler">Order update handler</param>
        /// <param name="userTradeHandler">User trade update handler</param>
        /// <param name="tradeSnapshot">Whether a trades snapshot should be pushed after subscription</param>
        /// <param name="orderSnapshot">Whether an order snapshot should be pushed after subscription</param>
        /// <param name="allStatusUpdates">Whether order updates should be send for all status updates or only for new, filled, canceled and expired events</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedOrderUpdate[]>> orderHandler,
            Action<DataEvent<KrakenUnifiedUserTradeUpdate[]>> userTradeHandler,
            bool? tradeSnapshot = null,
            bool? orderSnapshot = null,
            bool? allStatusUpdates = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user position updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/positions" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot should be pushed after subscription</param>
        /// <param name="withMargin">Stream the enriched payload with margin and risk figures for each position</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(
           SymbolClass symbolClass,
           Action<DataEvent<KrakenUnifiedPositionsUpdate>> handler,
           bool? snapshot = null,
           bool? withMargin = null,
           CancellationToken ct = default);
    }
}
