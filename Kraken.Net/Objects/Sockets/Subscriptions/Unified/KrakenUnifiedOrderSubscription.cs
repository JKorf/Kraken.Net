using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets.Queries;

namespace Kraken.Net.Objects.Sockets.Subscriptions.Unified
{
    internal class KrakenUnifiedOrderSubscription : Subscription
    {
        protected readonly bool? _tradeSnapshot;
        protected readonly bool? _orderSnapshot;
        protected readonly bool? _allStatusUpdates;
        protected readonly SymbolClass _class;
        protected readonly SocketApiClient _client;
        private readonly Action<DataEvent<KrakenUnifiedOrderUpdate[]>> _orderHandler;
        private readonly Action<DataEvent<KrakenUnifiedUserTradeUpdate[]>> _userTradeHandler;

        public KrakenUnifiedOrderSubscription(
            ILogger logger,
            SocketApiClient client,
            SymbolClass symbolClass,
            bool? tradeSnapshot,
            bool? orderSnapshot,
            bool? allStatusUpdates,
            Action<DataEvent<KrakenUnifiedOrderUpdate[]>> orderHandler,
            Action<DataEvent<KrakenUnifiedUserTradeUpdate[]>> userTradeHandler
            ) : base(logger, true)
        {
            _client = client;

            _class = symbolClass;
            _tradeSnapshot = tradeSnapshot;
            _orderSnapshot = orderSnapshot;
            _allStatusUpdates = allStatusUpdates;

            _orderHandler = orderHandler;
            _userTradeHandler = userTradeHandler;

            var classStr = EnumConverter.GetString(_class);
            MessageRouter = MessageRouter.Create([
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedOrderUpdate[]>>($"executions{classStr}", HandleSnapshot),
                MessageRoute.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedUserTradeUpdate[]>>($"executions{classStr}trade", HandleUpdate)
                ]);
        }

        private CallResult? HandleSnapshot(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedOrderUpdate[]> message)
        {
            var timestamp = message.Data.OrderByDescending(x => x.Timestamp).FirstOrDefault()?.Timestamp;
            if (timestamp != null)
                _client.UpdateTimeOffset(timestamp.Value);

            _orderHandler.Invoke(new DataEvent<KrakenUnifiedOrderUpdate[]>(_client.Exchange, message.Data, time, arg3)
                .WithStreamId(message.Channel)
                .WithSymbol(message.Data.Length > 0 ? message.Data[0].Symbol : null)
                .WithDataTimestamp(timestamp, _client.GetTimeOffset())
                .WithUpdateType(SocketUpdateType.Update));
            return CallResult.Ok();
        }

        private CallResult? HandleUpdate(SocketConnection connection, DateTime time, string? arg3, KrakenUnifiedSocketUpdate<KrakenUnifiedUserTradeUpdate[]> message)
        {
            var timestamp = message.Data.OrderByDescending(x => x.Timestamp).FirstOrDefault()?.Timestamp;
            if (timestamp != null)
                _client.UpdateTimeOffset(timestamp.Value);

            _userTradeHandler.Invoke(new DataEvent<KrakenUnifiedUserTradeUpdate[]>(_client.Exchange, message.Data, time, arg3)
                .WithStreamId(message.Channel)
                .WithSymbol(message.Data.Length > 0 ? message.Data[0].Symbol : null)
                .WithDataTimestamp(timestamp, _client.GetTimeOffset())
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
                        Channel = "executions",
                        Class = _class,
                        OrderStatus = _class == SymbolClass.Spot ? _allStatusUpdates : null,
                        SnapshotOrders = _orderSnapshot,
                        SnapshotTrades = _tradeSnapshot,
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
                        Channel = "executions",
                        Class = _class
                    }
                    }, Authenticated)
            {
            };
        }
    }
}
