using CryptoExchange.Net.Objects.Sockets;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Models.Socket.Unified;

namespace Kraken.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Unified websocket account API
    /// </summary>
    public interface IKrakenSocketClientUnifiedApiAccount
    {
        /// <summary>
        /// Subscribe to user balance updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/balances" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="snapshotHandler">Snapshot update handler</param>
        /// <param name="updateHandler">Update handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(
            Action<DataEvent<KrakenUnifiedBalanceSnapshot[]>> snapshotHandler,
            Action<DataEvent<KrakenUnifiedBalanceUpdate[]>> updateHandler,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user ledger updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/ledgers" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="handler">Update handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLedgerUpdatesAsync(
            Action<DataEvent<KrakenUnifiedLedgerUpdate[]>> handler,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user margin updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.kraken.com/exchange/api-reference/unified-ws/margin" /><br />
        /// Endpoint:<br />
        /// WS /v2/private
        /// </para>
        /// </summary>
        /// <param name="symbolClass">Symbol class</param>
        /// <param name="singleCollateralHandler">Single asset colleteral update handler</param>
        /// <param name="multiCollateralHandler">Multi asset colleteral update handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedSingleMarginUpdate>> singleCollateralHandler,
            Action<DataEvent<KrakenUnifiedMultiMarginUpdate>> multiCollateralHandler,
            CancellationToken ct = default);
    }
}
