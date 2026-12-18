using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets.Queries;

namespace Kraken.Net.Objects.Sockets.Subscriptions.Unified
{
    internal class KrakenUnifiedBalancesSubscription : Subscription
    {
        protected readonly SocketApiClient _client;
        private readonly Action<DataEvent<KrakenUnifiedBalanceSnapshot[]>> _snapshotHandler;
        private readonly Action<DataEvent<KrakenUnifiedBalanceUpdate[]>> _updateHandler;

        public KrakenUnifiedBalancesSubscription(
            ILogger logger,
            SocketApiClient client,
            Action<DataEvent<KrakenUnifiedBalanceSnapshot[]>> snapshotHandler,
            Action<DataEvent<KrakenUnifiedBalanceUpdate[]>> updateHandler
            ) : base(logger, true)
        {
            _client = client;

            _updateHandler = updateHandler;
            _snapshotHandler = snapshotHandler;

            MessageRouter = MessageRouter.Create([
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedBalanceSnapshot[]>>("balancessnapshot", HandleSnapshot),
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedBalanceUpdate[]>>("balancesupdate", HandleUpdate)
                ]);
        }

        private CallResult? HandleSnapshot(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedBalanceSnapshot[]> message) 
        {
            _snapshotHandler.Invoke(new DataEvent<KrakenUnifiedBalanceSnapshot[]>(_client.Exchange, message.Data, time, arg3)
                .WithStreamId(message.Channel)
                .WithUpdateType(SocketUpdateType.Snapshot));
            return CallResult.Ok();
        }

        private CallResult? HandleUpdate(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedBalanceUpdate[]> message)
        {
            _updateHandler.Invoke(new DataEvent<KrakenUnifiedBalanceUpdate[]>(_client.Exchange, message.Data, time, arg3)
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
                        Channel = "balances",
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
                        Channel = "balances"
                    }
                    }, Authenticated)
            {
            };
        }
    }
}
