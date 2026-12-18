using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.TokenManagement;
using Kraken.Net.Enums;
using Kraken.Net.Interfaces.Clients.UnifiedApi;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets.Subscriptions.Unified;

namespace Kraken.Net.Clients.UnifiedApi
{
    /// <inheritdoc />
    internal partial class KrakenSocketClientUnifiedApiAccount : IKrakenSocketClientUnifiedApiAccount
    {
        #region fields

        private readonly KrakenSocketClientUnifiedApi _client;
        private readonly ILogger _logger;
        #endregion

        #region ctor

        internal KrakenSocketClientUnifiedApiAccount(ILogger logger, KrakenSocketClientUnifiedApi client) 
        {
            _logger = logger;
            _client = client;
        }
        #endregion

        #region Balances

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(
            Action<DataEvent<KrakenUnifiedBalanceSnapshot[]>> snapshotHandler,
            Action<DataEvent<KrakenUnifiedBalanceUpdate[]>> updateHandler,
            CancellationToken ct = default)
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, leaseResult.Error);

            var subscription = new KrakenUnifiedBalancesSubscription(_logger, _client, snapshotHandler, updateHandler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Ledger

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToLedgerUpdatesAsync(
            Action<DataEvent<KrakenUnifiedLedgerUpdate[]>> handler,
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
                Channel = "ledgers"
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedLedgerUpdate[]>(
                _logger,
                _client,
                subRequest,
                x => x.Data.OrderByDescending(x => x.Timestamp).First().Timestamp,
                null,
                true,
                handler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Margin

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedSingleMarginUpdate>> singleCollateralHandler,
            Action<DataEvent<KrakenUnifiedMultiMarginUpdate>> multiCollateralHandler,
            CancellationToken ct = default)
        {
            var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    KrakenExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "Unified",
                    _client.ApiCredentials!.Spot!.Key), ct).ConfigureAwait(false);
            if (!leaseResult.Success)
                return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, leaseResult.Error);

            var subscription = new KrakenUnifiedMarginSubscription(
                _logger,
                _client,
                symbolClass,
                singleCollateralHandler,
                multiCollateralHandler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
