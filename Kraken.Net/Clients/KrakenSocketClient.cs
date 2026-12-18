using CryptoExchange.Net.Clients;
using Kraken.Net.Clients.FuturesApi;
using Kraken.Net.Clients.SpotApi;
using Kraken.Net.Clients.UnifiedApi;
using Kraken.Net.Interfaces.Clients;
using Kraken.Net.Interfaces.Clients.FuturesApi;
using Kraken.Net.Interfaces.Clients.SpotApi;
using Kraken.Net.Interfaces.Clients.UnifiedApi;
using Kraken.Net.Objects.Options;
using Microsoft.Extensions.Options;

namespace Kraken.Net.Clients
{
    /// <inheritdoc cref="IKrakenSocketClient" />
    public class KrakenSocketClient : BaseSocketClient<KrakenEnvironment, KrakenCredentials>, IKrakenSocketClient
    {
        #region Api clients

        /// <inheritdoc />
        public IKrakenSocketClientSpotApi SpotApi { get; }
        /// <inheritdoc />
        public IKrakenSocketClientFuturesApi FuturesApi { get; }
        /// <inheritdoc />
        public IKrakenSocketClientUnifiedApi UnifiedApi { get; }

        #endregion

        #region ctor
        /// <summary>
        /// Create a new instance of the KrakenSocketClient
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public KrakenSocketClient(Action<KrakenSocketOptions>? optionsDelegate = null)
            : this(Options.Create(ApplyOptionsDelegate(optionsDelegate)), null)
        {
        }

        /// <summary>
        /// Create a new instance of the KrakenSocketClient
        /// </summary>
        /// <param name="loggerFactory">The logger</param>
        /// <param name="options">Option configuration</param>
        public KrakenSocketClient(IOptions<KrakenSocketOptions> options, ILoggerFactory? loggerFactory = null) : base(loggerFactory, "Kraken")
        {
            Initialize(options.Value);

            SpotApi = AddApiClient(new KrakenSocketClientSpotApi(loggerFactory, options.Value));
            FuturesApi = AddApiClient(new KrakenSocketClientFuturesApi(loggerFactory, options.Value));
            UnifiedApi = AddApiClient(new KrakenSocketClientUnifiedApi(loggerFactory, options.Value));
        }
        #endregion

        #region methods

        /// <summary>
        /// Set the default options to be used when creating new clients
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public static void SetDefaultOptions(Action<KrakenSocketOptions> optionsDelegate)
        {
            KrakenSocketOptions.Default = ApplyOptionsDelegate(optionsDelegate);
        }

        /// <inheritdoc />
        public override void SetApiCredentials(KrakenCredentials credentials)
        {
            if (credentials.Spot != null)
            {
                SpotApi.SetApiCredentials(credentials);
                UnifiedApi.SetApiCredentials(credentials);
            }

            if (credentials.Futures != null)
                FuturesApi.SetApiCredentials(credentials);
        }
        #endregion

    }
}
