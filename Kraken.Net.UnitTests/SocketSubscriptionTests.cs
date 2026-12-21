using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using Kraken.Net.Clients;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Models.Socket;
using Kraken.Net.Objects.Models.Socket.Futures;
using Kraken.Net.Objects.Models.Socket.Unified;
using Kraken.Net.Objects.Sockets;
using Kraken.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kraken.Net.UnitTests
{
    [TestFixture]
    public class SocketSubscriptionTests
    {
        [Test]
        public async Task ValidateConcurrentSpotSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new KrakenSocketClient(Options.Create(new KrakenSocketOptions
            {
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Spot", "wss://ws.kraken.com/v2", "data");
            await tester.ValidateConcurrentAsync<KrakenKlineUpdate[]>(
                (client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("ETH/USDT", Enums.KlineInterval.OneDay, handler),
                (client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("ETH/USDT", Enums.KlineInterval.OneHour, handler),
                "Concurrent");
        }

        [Test]
        public async Task ValidateSpotSubscriptions()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new TraceLoggerProvider());
            var client = new KrakenSocketClient(Options.Create(new KrakenSocketOptions 
            {
                OutputOriginalData = true,
                ApiCredentials = new KrakenCredentials().WithSpot("MTIz", "MTIz")
            }), loggerFactory);
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Spot", "wss://ws-auth.kraken.com", "data");
            await tester.ValidateAsync<KrakenTickerUpdate>((client, handler) => client.SpotApi.SubscribeToTickerUpdatesAsync("ETH/USDT", handler), "Ticker");
            await tester.ValidateAsync<KrakenKlineUpdate[]>((client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("ETH/USDT", Enums.KlineInterval.FiveMinutes, handler), "Kline", ignoreProperties: new List<string> { "timestamp" });
            await tester.ValidateAsync<KrakenTradeUpdate[]>((client, handler) => client.SpotApi.SubscribeToTradeUpdatesAsync("ETH/USDT", handler), "Trades");
            await tester.ValidateAsync<KrakenBookUpdate>((client, handler) => client.SpotApi.SubscribeToAggregatedOrderBookUpdatesAsync("ETH/USDT", 10, handler), "AggBook");
        }

        private static KrakenSocketClient CreateUnifiedClient()
        {

            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            return new KrakenSocketClient(Options.Create(new KrakenSocketOptions
            {
                OutputOriginalData = true,
                ApiCredentials = new KrakenCredentials().WithSpot("MTIz", "MTIz"),
                Environment = new KrakenEnvironment("UnitTest", "https://localhost", "wss://localhost", "wss://localhost", "http://localhost", "wss://localhost", "wss://localhost")
            }), logger);
        }

        [Test]
        public async Task ValidateConcurrentUnifiedSubscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/public", "data");
            await tester.ValidateConcurrentAsync<KrakenUnifiedKlineUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToKlineUpdatesAsync(Enums.SymbolClass.Derivatives, "PF_ETHUSD", Enums.KlineInterval.OneDay, handler),
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToKlineUpdatesAsync(Enums.SymbolClass.Derivatives, "PF_ETHUSD", Enums.KlineInterval.OneHour, handler),
                "Concurrent");
        }

        [Test]
        public async Task ValidateUnifiedSystemSubscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/public");
            await tester.ValidateAsync<KrakenEvent>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToHeartbeatUpdatesAsync(handler), "Heartbeat");
            await tester.ValidateAsync<KrakenStreamSystemStatus>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToSystemStatusUpdatesAsync(handler), "Status", nestedJsonProperty: "data", useFirstUpdateItem: true);
        }

        [Test]
        public async Task ValidateUnifiedExchangeDataSubscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/public", "data");
            await tester.ValidateAsync<KrakenUnifiedTickerUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToTickerUpdatesAsync(Enums.SymbolClass.Spot, "ETH/USDT", handler), "Ticker");
            await tester.ValidateAsync<KrakenUnifiedTickerUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToTickerUpdatesAsync(Enums.SymbolClass.Derivatives, "PF_CHFUSD", handler), "DerivativesTicker");
            await tester.ValidateAsync<KrakenUnifiedOrderBookUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToOrderBookUpdatesAsync(Enums.SymbolClass.Spot, "ETH/USDT", handler, 10), "Book");
            await tester.ValidateAsync<KrakenUnifiedKlineUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToKlineUpdatesAsync(Enums.SymbolClass.Spot, "ETH/USDT", Enums.KlineInterval.FiveMinutes, handler), "Kline");
            await tester.ValidateAsync<KrakenUnifiedTradeUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToTradeUpdatesAsync(Enums.SymbolClass.Spot, "ETH/USDT", handler), "Trades");
            await tester.ValidateAsync<KrakenUnifiedSymbolUpdate>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToSymbolUpdatesAsync(Enums.SymbolClass.Spot, handler), "Symbols");
            await tester.ValidateAsync<KrakenUnifiedRfqUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToRfqUpdatesAsync(Enums.SymbolClass.Derivatives, handler), "Rfq");
        }

        [Test]
        public async Task ValidateUnifiedAccountSubscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/private", "data");
            await tester.ValidateAsync<KrakenUnifiedBalanceSnapshot[]>(
                (client, handler) => client.UnifiedApi.Account.SubscribeToBalanceUpdatesAsync(handler, _ => { }), "BalanceSnapshot");
            await tester.ValidateAsync<KrakenUnifiedBalanceUpdate[]>(
                (client, handler) => client.UnifiedApi.Account.SubscribeToBalanceUpdatesAsync(_ => { }, handler), "BalanceUpdate");
            await tester.ValidateAsync<KrakenUnifiedLedgerUpdate[]>(
                (client, handler) => client.UnifiedApi.Account.SubscribeToLedgerUpdatesAsync(handler), "Ledger");
            await tester.ValidateAsync<KrakenUnifiedSingleMarginUpdate>(
                (client, handler) => client.UnifiedApi.Account.SubscribeToMarginUpdatesAsync(Enums.SymbolClass.Derivatives, handler, _ => { }), "SingleMargin");
            await tester.ValidateAsync<KrakenUnifiedMultiMarginUpdate>(
                (client, handler) => client.UnifiedApi.Account.SubscribeToMarginUpdatesAsync(Enums.SymbolClass.Derivatives, _ => { }, handler), "MultiMargin");
        }

        [Test]
        public async Task ValidateUnifiedTradingSubscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/private", "data");
            await tester.ValidateAsync<KrakenUnifiedOrderUpdate[]>(
                (client, handler) => client.UnifiedApi.Trading.SubscribeToOrderUpdatesAsync(Enums.SymbolClass.Spot, handler, _ => { }), "Orders");
            await tester.ValidateAsync<KrakenUnifiedPositionsUpdate>(
                (client, handler) => client.UnifiedApi.Trading.SubscribeToPositionUpdatesAsync(Enums.SymbolClass.Derivatives, handler), "Positions");
        }

        [Test]
        public async Task ValidateUnifiedUserTradeSubscription()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/private", "data");
            await tester.ValidateAsync<KrakenUnifiedUserTradeUpdate[]>(
                (client, handler) => client.UnifiedApi.Trading.SubscribeToOrderUpdatesAsync(Enums.SymbolClass.Spot, _ => { }, handler), "UserTrades");
        }

        [Test]
        public async Task UnifiedExecutionsPreserveOrderAndTradeBatches()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/private", "data");
            var batches = new List<(string Handler, string Ids, SocketUpdateType? Type)>();

            // The validator expects a single callback for the entire snapshot. Check all three batches from this synthetic message below.
            await tester.ValidateAsync<KrakenUnifiedUserTradeUpdate[]>(
                (client, handler) => client.UnifiedApi.Trading.SubscribeToOrderUpdatesAsync(Enums.SymbolClass.Derivatives,
                    orders => batches.Add(("orders", string.Join(",", orders.Data.Select(x => x.OrderId)), orders.UpdateType)),
                    trades =>
                    {
                        batches.Add(("trades", string.Join(",", trades.Data.Select(x => x.ExecutionId)), trades.UpdateType));
                        handler(trades);
                    }),
                "MixedExecutions", skipUpdateValidation: true);

            Assert.That(batches, Is.EqualTo(new (string, string, SocketUpdateType?)[]
            {
                ("orders", "first", SocketUpdateType.Snapshot),
                ("trades", "fill-1,fill-2", SocketUpdateType.Snapshot),
                ("orders", "last", SocketUpdateType.Snapshot)
            }));
        }

        [Test]
        public async Task ValidateUnifiedLevel3Subscriptions()
        {
            using var client = CreateUnifiedClient();
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Unified", "wss://localhost/v2/private", "data");
            await tester.ValidateAsync<KrakenUnifiedL3OrderBookUpdate[]>(
                (client, handler) => client.UnifiedApi.ExchangeData.SubscribeToL3OrderBookUpdatesAsync(Enums.SymbolClass.Spot, "ETH/USDT", handler, 10), "Level3");
        }

        [Test]
        public async Task ValidateFuturesSubscriptions()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new TraceLoggerProvider());
            var client = new KrakenSocketClient(Options.Create(new KrakenSocketOptions
            {
                OutputOriginalData = true,
                ApiCredentials = new KrakenCredentials().WithFutures("MTIz", "MTIz")
            }), loggerFactory);
            var tester = new SocketSubscriptionValidator<KrakenSocketClient>(client, "Subscriptions/Futures", "wss://futures.kraken.com");
            await tester.ValidateAsync<KrakenFuturesTickerUpdate>((client, handler) => client.FuturesApi.SubscribeToTickerUpdatesAsync("PF_ETHUSD", handler), "Ticker");

            await tester.ValidateAsync<KrakenFuturesOpenOrdersUpdate>((client, handler) => client.FuturesApi.SubscribeToOpenOrdersUpdatesAsync(false, null, handler), "OrderUpdate");
            await tester.ValidateAsync<KrakenFuturesUserTradesUpdate>((client, handler) => client.FuturesApi.SubscribeToUserTradeUpdatesAsync(handler), "UserTrade");

        }
    }
}
