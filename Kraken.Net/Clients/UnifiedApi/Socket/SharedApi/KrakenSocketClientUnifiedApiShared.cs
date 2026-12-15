using CryptoExchange.Net.SharedApis;
using Kraken.Net.Interfaces.Clients.UnifiedApi;

namespace Kraken.Net.Clients.UnifiedApi
{
    internal partial class KrakenSocketClientUnifiedSharedApi :
        SharedApiBase,
        IKrakenSocketClientUnifiedSharedApi
    {
        private readonly KrakenSocketClientUnifiedApi _api;

        private const string _topicId = "KrakenUnified";
        private const string _exchangeName = "Kraken";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(KrakenExchange.Metadata, this);

        public KrakenSocketClientUnifiedSharedApi(KrakenSocketClientUnifiedApi api)
            : base(
                  SharedTransport.Socket,
                  api,
                  new[] { TradingMode.Spot, TradingMode.PerpetualLinear, TradingMode.PerpetualInverse, TradingMode.DeliveryLinear, TradingMode.DeliveryInverse },
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
            );
        }

        /// <inheritdoc />
        public Task UnsubscribeAllAsync() => _api.UnsubscribeAllAsync();

    }
}
