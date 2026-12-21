using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Sockets.Queries;

namespace Kraken.Net.Objects.Sockets.Subscriptions.Unified
{
    internal class KrakenUnifiedMarginSubscription : Subscription
    {
        protected readonly SocketApiClient _client;
        protected readonly SymbolClass _class;
        private readonly Action<DataEvent<KrakenUnifiedSingleMarginUpdate>> _singleCollateralHandler;
        private readonly Action<DataEvent<KrakenUnifiedMultiMarginUpdate>> _multiCollateralHandler;

        public KrakenUnifiedMarginSubscription(
            ILogger logger,
            SocketApiClient client,
            SymbolClass symbolClass,
            Action<DataEvent<KrakenUnifiedSingleMarginUpdate>> singleCollateralHandler,
            Action<DataEvent<KrakenUnifiedMultiMarginUpdate>> multiCollateralHandler
            ) : base(logger, true)
        {
            _client = client;
            _class = symbolClass;
            _singleCollateralHandler = singleCollateralHandler;
            _multiCollateralHandler = multiCollateralHandler;

            MessageRouter = MessageRouter.Create([
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedSingleMarginUpdate>>("marginsingle_collateral", HandleUpdate),
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedMultiMarginUpdate>>("marginmulti_collateral", HandleUpdate)
                ]);
        }

        private CallResult? HandleUpdate(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedSingleMarginUpdate> message) 
        {
            _singleCollateralHandler.Invoke(new DataEvent<KrakenUnifiedSingleMarginUpdate>(_client.Exchange, message.Data, time, arg3)
                .WithStreamId(message.Channel)
                .WithUpdateType(SocketUpdateType.Update));
            return CallResult.Ok();
        }

        private CallResult? HandleUpdate(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedMultiMarginUpdate> message)
        {
            _multiCollateralHandler.Invoke(new DataEvent<KrakenUnifiedMultiMarginUpdate>(_client.Exchange, message.Data, time, arg3)
                .WithStreamId(message.Channel)
                .WithUpdateType(SocketUpdateType.Update));
            return CallResult.Ok();
        }

        protected override Query? GetSubQuery(SocketConnection connection)
        {
            return new KrakenSpotQueryV2<KrakenSocketSubResponse, KrakenSocketUnifiedRequest>(
                _client,
                new KrakenSocketRequestV2<KrakenSocketUnifiedRequest>()
                {
                    Method = "subscribe",
                    RequestId = ExchangeHelpers.NextId(),
                    Parameters = new KrakenSocketUnifiedRequest
                    {
                        Channel = "margin",
                        Class = _class,
                        Token = TokenLease!.Token.Token
                    }
                }, Authenticated)
            {
            };
        }

        protected override Query? GetUnsubQuery(SocketConnection connection)
        {
            return new KrakenSpotQueryV2<KrakenSocketSubResponse, KrakenSocketUnifiedRequest>(
                _client,
                new KrakenSocketRequestV2<KrakenSocketUnifiedRequest>()
                {
                    Method = "unsubscribe",
                    RequestId = ExchangeHelpers.NextId(),
                    Parameters = new KrakenSocketUnifiedRequest
                    {
                        Channel = "margin",
                        Class = _class,
                        Token = TokenLease!.Token.Token
                    }
                }, Authenticated)
            {
            };
        }
    }
}
