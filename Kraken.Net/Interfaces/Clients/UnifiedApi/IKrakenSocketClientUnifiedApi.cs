using CryptoExchange.Net.Interfaces.Clients;

namespace Kraken.Net.Interfaces.Clients.UnifiedApi
{
    /// <summary>
    /// Unified websocket API
    /// </summary>
    public interface IKrakenSocketClientUnifiedApi : ISocketApiClient<KrakenCredentials>, IDisposable
    {
        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        IKrakenSocketClientUnifiedSharedApi SharedApi { get; }

        /// <summary>
        /// Account API
        /// </summary>
        IKrakenSocketClientUnifiedApiAccount Account { get; }
        /// <summary>
        /// Exchange/Market data API
        /// </summary>
        IKrakenSocketClientUnifiedApiExchangeData ExchangeData { get; }
        /// <summary>
        /// Trading API
        /// </summary>
        IKrakenSocketClientUnifiedApiTrading Trading { get; }
    }
}
