using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Sockets.Queries;

namespace Kraken.Net.Objects.Sockets.Subscriptions.Unified
{
    internal abstract class KrakenUnifiedSubscription: Subscription
    {
        protected readonly SocketApiClient _client;
        protected KrakenSocketUnifiedRequest _subRequest;

        public KrakenUnifiedSubscription(
            ILogger logger,
            SocketApiClient client,
            KrakenSocketUnifiedRequest subRequest,
            bool auth) : base(logger, auth)
        {
            _client = client;
            _subRequest = subRequest;

            IndividualSubscriptionCount = subRequest.Symbol?.Length ?? 1;
        }

        protected override Query? GetSubQuery(SocketConnection connection)
        {
            if (Authenticated)
                _subRequest.Token = TokenLease?.Token.Token;

            return new KrakenSpotQueryV2<KrakenSocketSubResponse, KrakenSocketUnifiedRequest>(
                _client,
                new KrakenSocketRequestV2<KrakenSocketUnifiedRequest>()
                {
                    Method = "subscribe",
                    RequestId = ExchangeHelpers.NextId(),
                    Parameters = _subRequest
                }, Authenticated)
            {
                RequiredResponses = _subRequest.Symbol?.Count() ?? 1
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
                    Parameters = _subRequest
                }, Authenticated)
            {
                RequiredResponses = _subRequest.Symbol?.Count() ?? 1
            };
        }
    }


    internal class KrakenUnifiedSubscription<T> : KrakenUnifiedSubscription
    {
        private readonly Action<DataEvent<T>> _handler;
        private readonly Func<KrakenUnifiedSocketUpdate<T>, DateTime>? _timestampMapper;
        private readonly Func<KrakenUnifiedSocketUpdate<T>, string>? _symbolMapper;

        public KrakenUnifiedSubscription(
            ILogger logger,
            SocketApiClient client,
            KrakenSocketUnifiedRequest subRequest,
            Func<KrakenUnifiedSocketUpdate<T>, DateTime>? timestampMapper,
            Func<KrakenUnifiedSocketUpdate<T>, string>? symbolMapper,
            bool auth,
            Action<DataEvent<T>> handler) : base(logger, client, subRequest, auth)
        {
            _timestampMapper = timestampMapper;
            _symbolMapper = symbolMapper;
            _handler = handler;

            var topicFilters = subRequest.Symbol?.Select(x => GetTopicFilter(x, subRequest)).ToArray();
            if (topicFilters != null)
                MessageRouter = MessageRouter.CreateForEvent<KrakenUnifiedSocketUpdate<T>>(subRequest.Channel, topicFilters, DoHandleMessage);
            else
                MessageRouter = MessageRouter.CreateForEvent<KrakenUnifiedSocketUpdate<T>>(subRequest.Channel, DoHandleMessage);
        }

        private string GetTopicFilter(string symbol, KrakenSocketUnifiedRequest request)
        {
            var filter = symbol;
            if (request.Interval != null)
                filter += request.Interval;
            return filter;
        }


        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, KrakenUnifiedSocketUpdate<T> message)
        {
            var update = new DataEvent<T>(_client.Exchange, message.Data, receiveTime, originalData)
                .WithStreamId(message.Channel)
                .WithUpdateType(message.Type.Equals("snapshot", StringComparison.OrdinalIgnoreCase) ? SocketUpdateType.Snapshot : SocketUpdateType.Update);

            if (_symbolMapper != null)
                update = update.WithSymbol(_symbolMapper(message));

            if (_timestampMapper != null)
            {
                var dataTimestamp = _timestampMapper(message);
                _client.UpdateTimeOffset(dataTimestamp);
                update = update.WithDataTimestamp(dataTimestamp, _client.GetTimeOffset());
            }

            _handler.Invoke(update);
            return CallResult.Ok();
        }

    }
}
