using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using Kraken.Net.Objects.Internal;
using Kraken.Net.Objects.Models.Socket.Unified;

namespace Kraken.Net.Clients.MessageHandlers
{
    internal class KrakenSocketUnifiedMessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(KrakenExchange._serializerContext);

        public KrakenSocketUnifiedMessageHandler()
        {
            AddTopicMapping<KrakenUnifiedSocketUpdate<KrakenUnifiedTickerUpdate[]>>(x => x.Data[0].Symbol);
            AddTopicMapping<KrakenUnifiedSocketUpdate<KrakenUnifiedOrderBookUpdate[]>>(x => x.Data[0].Symbol);
            AddTopicMapping<KrakenUnifiedSocketUpdate<KrakenUnifiedKlineUpdate[]>>(x => x.Data[0].Symbol + x.Data[0].Interval);
            AddTopicMapping<KrakenUnifiedSocketUpdate<KrakenUnifiedTradeUpdate[]>>(x => x.Data[0].Symbol);
            AddTopicMapping<KrakenUnifiedSocketUpdate<KrakenUnifiedL3OrderBookUpdate[]>>(x => x.Data[0].Symbol);
        }

        protected override MessageTypeDefinition[] TypeEvaluators { get; } = [

             new MessageTypeDefinition {
                ForceIfFound = true,
                Fields = [
                    new PropertyFieldReference("req_id"),
                ],
                TypeIdentifierCallback = x => x.FieldValue("req_id")!
            },

             new MessageTypeDefinition {

                Fields = [
                    new PropertyFieldReference("channel").WithEqualConstraint("balances"),
                    new PropertyFieldReference("type")
                ],
                TypeIdentifierCallback = x => x.FieldValue("channel")! + x.FieldValue("type")!
            },

             new MessageTypeDefinition {

                Fields = [
                    new PropertyFieldReference("channel").WithEqualConstraint("margin"),
                    new PropertyFieldReference("type")
                ],
                TypeIdentifierCallback = x => x.FieldValue("channel")! + x.FieldValue("type")!
            },

             new MessageTypeDefinition {

                Fields = [
                    new PropertyFieldReference("channel").WithEqualConstraint("executions"),
                    new PropertyFieldReference("asset_class"),
                    new PropertyFieldReference("exec_type"){ Depth = 3 }.WithNotEqualConstraint("trade")
                ],
                TypeIdentifierCallback = x => x.FieldValue("channel")! + x.FieldValue("asset_class")!
            },

             new MessageTypeDefinition {

                Fields = [
                    new PropertyFieldReference("channel").WithEqualConstraint("executions"),
                    new PropertyFieldReference("asset_class"),
                    new PropertyFieldReference("exec_type"){ Depth = 3 }.WithEqualConstraint("trade")
                ],
                TypeIdentifierCallback = x => x.FieldValue("channel")! + x.FieldValue("asset_class")! + x.FieldValue("exec_type")!
            },

             new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("channel"),
                ],
                TypeIdentifierCallback = x => x.FieldValue("channel")!
            },
        ];
    }
}
