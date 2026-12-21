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
            MessageRouter = MessageRouter.CreateForEvent<KrakenUnifiedSocketUpdate<KrakenUnifiedUserTradeUpdate[]>>(
                $"executions{classStr}", HandleExecutions);
        }

        private CallResult HandleExecutions(SocketConnection connection, DateTime time, string? originalData, KrakenUnifiedSocketUpdate<KrakenUnifiedUserTradeUpdate[]> message)
        {
            var updateType = message.Type == "snapshot" ? SocketUpdateType.Snapshot : SocketUpdateType.Update;

            // Kraken can interleave orders and trades in one message. Group only adjacent entries
            // so an order, two trades and another order reach the handlers in three callbacks.
            var start = 0;
            while (start < message.Data.Length)
            {
                var (batch, isTrade, timestamp) = GetNextBatch(message.Data, start);
                _client.UpdateTimeOffset(timestamp);

                var update = new DataEvent<KrakenUnifiedUserTradeUpdate[]>(_client.Exchange, batch, time, originalData)
                    .WithStreamId(message.Channel)
                    .WithSymbol(batch[0].Symbol)
                    .WithDataTimestamp(timestamp, _client.GetTimeOffset())
                    .WithUpdateType(updateType);

                if (isTrade)
                    _userTradeHandler(update);
                else
                    _orderHandler(update.ToType<KrakenUnifiedOrderUpdate[]>(batch));

                start += batch.Length;
            }

            return CallResult.Ok();
        }

        private static (KrakenUnifiedUserTradeUpdate[] Batch, bool IsTrade, DateTime Timestamp) GetNextBatch(
            KrakenUnifiedUserTradeUpdate[] executions, int start)
        {
            var isTrade = executions[start].OrderEventType == OrderEventType.Trade;
            var latestTimestamp = executions[start].Timestamp;
            var end = start + 1;
            while (end < executions.Length)
            {
                var next = executions[end];
                var nextIsTrade = next.OrderEventType == OrderEventType.Trade;
                if (nextIsTrade != isTrade)
                    break;

                if (next.Timestamp > latestTimestamp)
                    latestTimestamp = next.Timestamp;
                end++;
            }

            var count = end - start;
            var batch = count == executions.Length ? executions : executions.AsSpan(start, count).ToArray();
            return (batch, isTrade, latestTimestamp);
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
                        Class = _class,
                        Token = TokenLease!.Token.Token
                    }
                }, Authenticated)
            {
            };
        }
    }
}
