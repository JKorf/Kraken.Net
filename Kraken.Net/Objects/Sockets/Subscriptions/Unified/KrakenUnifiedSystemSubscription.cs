using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Kraken.Net.Objects.Sockets.Subscriptions.Spot
{
    internal class KrakenUnifiedSystemSubscription<T> : Subscription
    {
        private readonly Action<DateTime, string?, T> _handler;

        public KrakenUnifiedSystemSubscription(ILogger logger, string channel, Action<DateTime, string?, T> handler) : base(logger, false)
        {
            _handler = handler;

            MessageRouter = MessageRouter.CreateForEvent<T>(channel, DoHandleMessage);
        }

        protected override Query? GetSubQuery(SocketConnection connection) => null;

        protected override Query? GetUnsubQuery(SocketConnection connection) => null;

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, T message)
        {
            _handler?.Invoke(receiveTime, originalData, message);
            return CallResult.Ok();
        }
    }
}
