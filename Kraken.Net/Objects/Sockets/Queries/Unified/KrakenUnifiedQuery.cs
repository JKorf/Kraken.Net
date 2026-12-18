using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Kraken.Net.Objects.Internal;

namespace Kraken.Net.Objects.Sockets.Queries.Unified
{
    internal class KrakenUnifiedQuery<TResponse> : Query<KrakenSocketResponseV2<TResponse>>
    {
        private readonly SocketApiClient _client;

        public KrakenUnifiedQuery(SocketApiClient client, KrakenUnifiedSocketRequest request, bool authenticated) : base(request, authenticated)
        {
            _client = client;
            MessageRouter = MessageRouter.CreateForQuery<KrakenSocketResponseV2<TResponse>>(request.RequestId.ToString(), HandleMessage);
        }

        public CallResult<KrakenSocketResponseV2<TResponse>> HandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, KrakenSocketResponseV2<TResponse> message)
        {
            if (message.Success)
                return CallResult.Ok(message, originalData);
            
            return CallResult.Fail<KrakenSocketResponseV2<TResponse>>(new ServerError(message.Error!, _client.GetErrorInfo("Subscription", message.Error!)), originalData);
        }
    }
}
