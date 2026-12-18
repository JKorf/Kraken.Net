using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.TokenManagement;
using Kraken.Net.Enums;
using Kraken.Net.Interfaces.Clients.UnifiedApi;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models.Socket;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets;
using Kraken.Net.Objects.Sockets.Subscriptions.Spot;
using Kraken.Net.Objects.Sockets.Subscriptions.Unified;

namespace Kraken.Net.Clients.UnifiedApi
{
    /// <inheritdoc />
    internal partial class KrakenSocketClientUnifiedApiExchangeData : IKrakenSocketClientUnifiedApiExchangeData
    {
        #region fields

        private readonly KrakenSocketClientUnifiedApi _client;
        private readonly ILogger _logger;
        #endregion

        #region ctor

        internal KrakenSocketClientUnifiedApiExchangeData(ILogger logger, KrakenSocketClientUnifiedApi client) 
        {
            _logger = logger;
            _client = client;
        }
        #endregion

        #region Heartbeat

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToHeartbeatUpdatesAsync(Action<DataEvent<KrakenEvent>> handler, CancellationToken ct = default)
        {
            var subscription = new KrakenUnifiedSystemSubscription<KrakenEvent>(_logger, "heartbeat", (time, original, data) =>
            {
                handler.Invoke(
                    new DataEvent<KrakenEvent>(_client.Exchange, data, time, original)
                        .WithStreamId("status")
                    );
            });
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region System Status

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToSystemStatusUpdatesAsync(Action<DataEvent<KrakenStreamSystemStatus>> handler, CancellationToken ct = default)
        {
            var subscription = new KrakenUnifiedSystemSubscription<KrakenUnifiedSocketUpdate<KrakenStreamSystemStatus[]>>(_logger, "status", (time, original, data) =>
            {
                handler.Invoke(
                    new DataEvent<KrakenStreamSystemStatus>(_client.Exchange, data.Data[0], time, original)
                        .WithStreamId("status")
                    );
            });
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Ticker

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedTickerUpdate[]>> handler,
            CancellationToken ct = default)
            => SubscribeToTickerUpdatesAsync(symbolClass, [symbol], handler, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedTickerUpdate[]>> handler,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "ticker",
                Class = symbolClass,
                Symbol = symbols.ToArray()
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedTickerUpdate[]>(
                _logger,
                _client,
                subRequest,
                x => x.Data.OrderByDescending(x => x.Timestamp).First().Timestamp,
                x => x.Data[0].Symbol,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Order Book

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedOrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default)
            => SubscribeToOrderBookUpdatesAsync(symbolClass, [symbol], handler, depth, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedOrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "book",
                Class = symbolClass,
                Depth = depth,
                Symbol = symbols.ToArray()
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedOrderBookUpdate[]>(
                _logger,
                _client,
                subRequest,
                x => x.Data.OrderByDescending(x => x.Timestamp).First().Timestamp,
                x => x.Data[0].Symbol,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Klines

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            KlineInterval interval,
            Action<DataEvent<KrakenUnifiedKlineUpdate[]>> handler,
            TickType? type = null,
            bool? snapshot = null,
            CancellationToken ct = default)
            => SubscribeToKlineUpdatesAsync(symbolClass, [symbol], interval, handler, type, snapshot, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            KlineInterval interval,
            Action<DataEvent<KrakenUnifiedKlineUpdate[]>> handler,
            TickType? type = null,
            bool? snapshot = null,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "ohlc",
                Class = symbolClass,
                Symbol = symbols.ToArray(),
                Interval = (int)interval / 60,
                TickType = type,
                Snapshot = snapshot
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedKlineUpdate[]>(
                _logger,
                _client,
                subRequest,
                x => x.Data.OrderByDescending(x => x.Timestamp).First().Timestamp,
                x => x.Data[0].Symbol,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Trades

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedTradeUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default)
            => SubscribeToTradeUpdatesAsync(symbolClass, [symbol], handler, snapshot, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedTradeUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "trade",
                Class = symbolClass,
                Symbol = symbols.ToArray(),
                Snapshot = snapshot
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedTradeUpdate[]>(
                _logger,
                _client,
                subRequest,
                x => x.Data.OrderByDescending(x => x.Timestamp).First().Timestamp,
                x => x.Data[0].Symbol,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Symbols

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToSymbolUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedSymbolUpdate>> handler,
            bool? snapshot = null,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "instrument",
                Class = symbolClass,
                Snapshot = snapshot
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedSymbolUpdate>(
                _logger,
                _client,
                subRequest,
                null,
                null,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region L3 Order Book

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToL3OrderBookUpdatesAsync(
            SymbolClass symbolClass,
            string symbol,
            Action<DataEvent<KrakenUnifiedL3OrderBookUpdate[]>> handler,
            int? depth = null,
            CancellationToken ct = default)
            => SubscribeToL3OrderBookUpdatesAsync(symbolClass, [symbol], handler, depth, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToL3OrderBookUpdatesAsync(
            SymbolClass symbolClass,
            IEnumerable<string> symbols,
            Action<DataEvent<KrakenUnifiedL3OrderBookUpdate[]>> handler,
            int? depth = null,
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
                Channel = "level3",
                Class = symbolClass,
                Depth = depth,
                Symbol = symbols.ToArray()
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedL3OrderBookUpdate[]>(
                _logger,
                _client,
                subRequest,
                null,
                x => x.Data[0].Symbol,
                true,
                handler)
            {
                TokenLease = leaseResult.Data
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/private"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Rfq

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedRfqUpdate[]>> handler,
            bool? snapshot = null,
            CancellationToken ct = default)
        {
            var subRequest = new KrakenSocketUnifiedRequest
            {
                Channel = "rfqs",
                Class = symbolClass,
                Snapshot = snapshot
            };

            var subscription = new KrakenUnifiedSubscription<KrakenUnifiedRfqUpdate[]>(
                _logger,
                _client,
                subRequest,
                null,
                null,
                false,
                handler);
            return await _client.SubscribeInternalAsync(_client.BaseAddress.AppendPath("/v2/public"), subscription, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
