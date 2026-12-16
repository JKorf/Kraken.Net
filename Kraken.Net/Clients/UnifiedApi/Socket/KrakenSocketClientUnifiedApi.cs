using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.TokenManagement;
using Kraken.Net.Clients.MessageHandlers;
using Kraken.Net.Interfaces.Clients.UnifiedApi;
using Kraken.Net.Objects;
using Kraken.Net.Objects.Options;
using Kraken.Net.Objects.Sockets.Queries;
using Kraken.Net.Objects.Sockets.Subscriptions.Spot;
using Microsoft.Extensions.Options;
using System.Net.WebSockets;

namespace Kraken.Net.Clients.UnifiedApi
{
    /// <inheritdoc />
    internal partial class KrakenSocketClientUnifiedApi : SocketApiClient<KrakenEnvironment, KrakenAuthenticationProvider, KrakenCredentials>, IKrakenSocketClientUnifiedApi
    {
        private readonly Lazy<KrakenSocketClientUnifiedSharedApi> _sharedApi;

        private readonly ILoggerFactory? _loggerFactory;
        private KrakenRestClient? _tokenClient;
        internal TokenManager TokenManager { get; }
        private KrakenRestClient TokenClient
        {
            get
            {
                if (_tokenClient == null)
                {
                    _tokenClient = new KrakenRestClient(null, _loggerFactory, Options.Create(new KrakenRestOptions
                    {
                        ApiCredentials = ApiCredentials,
                        Environment = ClientOptions.Environment,
                        Proxy = ClientOptions.Proxy,
                        NonceProvider = ClientOptions.NonceProvider,
                        OutputOriginalData = ClientOptions.OutputOriginalData
                    }));
                }

                return _tokenClient;
            }
        }
        protected override ErrorMapping ErrorMapping => KrakenErrors.UnifiedMapping;

        #region fields

        /// <inheritdoc />
        public new KrakenSocketOptions ClientOptions => (KrakenSocketOptions)base.ClientOptions;

        public IKrakenSocketClientUnifiedApiAccount Account { get; }
        public IKrakenSocketClientUnifiedApiExchangeData ExchangeData { get; }
        public IKrakenSocketClientUnifiedApiTrading Trading { get; }

        #endregion

        #region ctor

        internal KrakenSocketClientUnifiedApi(ILoggerFactory? loggerFactory, KrakenSocketOptions options) :
            base(loggerFactory, KrakenExchange.Metadata.Id, options.Environment.UnifiedSocketBaseAddress, options, options.SpotOptions)
        {
            _loggerFactory = loggerFactory;
            _sharedApi = new(() => new KrakenSocketClientUnifiedSharedApi(this));

            Account = new KrakenSocketClientUnifiedApiAccount(_logger, this);
            ExchangeData = new KrakenSocketClientUnifiedApiExchangeData(_logger, this);
            Trading = new KrakenSocketClientUnifiedApiTrading(_logger, this);

            RateLimiter = KrakenExchange.RateLimiter.UnifiedSocket;

            AddSystemSubscription(new HeartbeatSubscription(_logger));
            AddSystemSubscription(new SystemStatusSubscription(_logger));

            RegisterPeriodicQuery(
                "Ping",
                TimeSpan.FromSeconds(30),
                x => new KrakenSpotPingQuery(),
                (connection, result) =>
                {
                    if (result.Error?.ErrorType == ErrorType.Timeout)
                    {
                        // Ping timeout, reconnect
                        _logger.LogWarning("[Sckt {SocketId}] Ping response timeout, reconnecting", connection.SocketId);
                        _ = connection.TriggerReconnectAsync();
                    }
                });

            TokenManager = new TokenManager(
                KrakenExchange.Metadata.Id,
                loggerFactory,
                TimeSpan.FromMinutes(15),
                TimeSpan.FromMinutes(14),
                startToken: RequestWebsocketTokenAsync,
                managementType: TokenManagementType.Cached);
        }
        #endregion

        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(KrakenExchange._serializerContext));

        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new KrakenSocketUnifiedMessageHandler();

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
        {
            if (quoteAsset.Equals(SharedSymbol.UsdOrStable, StringComparison.InvariantCultureIgnoreCase))
                quoteAsset = "USD";

            // Note; assets not mapped to exchange name, websocket API expects BTC (common name) instead of XBT
            return $"{baseAsset.ToUpperInvariant()}/{quoteAsset.ToUpperInvariant()}";
        }

        /// <inheritdoc />
        public IKrakenSocketClientUnifiedSharedApi SharedApi => _sharedApi.Value;

        /// <inheritdoc />
        protected override KrakenAuthenticationProvider CreateAuthenticationProvider(KrakenCredentials credentials)
            => new KrakenAuthenticationProvider(credentials, ClientOptions.NonceProvider ?? new KrakenNonceProvider());

        internal Task<WebSocketResult<UpdateSubscription>> SubscribeInternalAsync(string url, Subscription subscription, CancellationToken ct) 
            => base.SubscribeAsync(url, subscription, ct);

        internal Task<QueryResult<T>> QueryInternalAsync<T>(string url, Query<T> query, CancellationToken ct)
            => base.QueryAsync(url, query, ct);

        /// <inheritdoc />
        protected override async Task<CallResult> RevitalizeRequestAsync(Subscription subscription)
        {
            if (subscription.TokenLease == null)
                return CallResult.Ok(); // Not an authenticated subscription, no need to revitalize

            var scope = new TokenScope(
                    KrakenExchange.Metadata.Id,
                    EnvironmentName,
                    "Unified",
                    ApiCredentials!.Spot!.Key);

            return await TokenManager.AcquireAndReplaceAsync(subscription, scope).ConfigureAwait(false);
        }

        private async Task<CallResult<string>> RequestWebsocketTokenAsync(TokenScope tokenScope, CancellationToken ct)
        {
            if (EnvironmentName == "UnitTest")
                return CallResult.Ok("123");

            var result = await TokenClient.SpotApi.Account.GetWebsocketTokenAsync(ct).ConfigureAwait(false);
            if (!result.Success)
                return CallResult.Fail<string>(result.Error);

            return CallResult.Ok(result.Data.Token);
        }
    }
}
