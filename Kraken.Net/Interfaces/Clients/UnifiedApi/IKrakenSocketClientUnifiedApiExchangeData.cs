using CryptoExchange.Net.Objects.Sockets;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Models.Socket;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets;

namespace Kraken.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Unified websocket exchange data API
    /// </summary>
    public interface IKrakenSocketClientUnifiedApiExchangeData
    {
        /// <summary>
        /// Subscribe to heartbeat updates. Note that these are only send when there is an other active subscription
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/heartbeat" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToHeartbeatUpdatesAsync(Action<DataEvent<KrakenEvent>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to system status updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/status" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToSystemStatusUpdatesAsync(Action<DataEvent<KrakenStreamSystemStatus>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/ticker" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbol">Symbol to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedTickerUpdate[]>> handler,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/ticker" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbols">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedTickerUpdate[]>> handler,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to incremental order book updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/book" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbol">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="depth">Depth of the book, defaults to 10. 10, 25, 100, 500 or 1000.</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedOrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to incremental order book updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/book" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbols">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="depth">Depth of the book, defaults to 10. 10, 25, 100, 500 or 1000.</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedOrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candle updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/ohlc" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbols">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="type">Tick type</param>
        /// <param name="interval">Kline interval</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            KlineInterval interval,
            Action<DataEvent<KrakenUnifiedKlineUpdate[]>> handler,
            TickType? type = null,
            bool? snapshot = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candle updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/ohlc" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbol">Symbol to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="interval">Kline interval</param>
        /// <param name="handler">Data handler</param>
        /// <param name="type">Tick type</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            KlineInterval interval,
            Action<DataEvent<KrakenUnifiedKlineUpdate[]>> handler,
            TickType? type = null,
            bool? snapshot = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/trade" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbols">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedTradeUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/trade" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">The symbol class</param>
        /// <param name="symbol">Symbol to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedTradeUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to symbol/asset updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/instrument" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToSymbolUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedSymbolUpdate>> handler,
            bool? snapshot = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to level 3 order book updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/level3" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="symbol">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="depth">Book depth, 10, 100 or 1000</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToL3OrderBookUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedL3OrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to level 3 order book updates. Requires authentication
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/level3" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="symbols">Symbols to subscribe to, for example `PF_ETHUSD`.</param>
        /// <param name="handler">Data handler</param>
        /// <param name="depth">Book depth, 10, 100 or 1000</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToL3OrderBookUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedL3OrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to RFQ updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/rfqs" /><br />
        /// Endpoint:<br />
        /// WS /v2/public
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="handler">Data handler</param>
        /// <param name="snapshot">Whether a snapshot of recent data should be pushed upon subscription</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedRfqUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default);
    }
}
