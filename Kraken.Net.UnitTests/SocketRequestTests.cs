using Kraken.Net.Clients;
using Kraken.Net.Enums;
using Kraken.Net.Objects.Models;
using Kraken.Net.Objects.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using CryptoExchange.Net.Authentication;
using Kraken.Net.Objects.Models.Socket;

namespace Kraken.Net.UnitTests
{
    [TestFixture]
    public class SocketRequestTests
    {
        private KrakenSocketClient CreateClient()
        {
            var fact = new LoggerFactory();
            fact.AddProvider(new TraceLoggerProvider());
            var client = new KrakenSocketClient(Options.Create(new KrakenSocketOptions
            {
                OutputOriginalData = true,
                RequestTimeout = TimeSpan.FromSeconds(5),
                ApiCredentials = new KrakenCredentials().WithSpot("MTIz", "MTIz"),
                Environment = new KrakenEnvironment("UnitTest", "https://localhost", "wss://localhost", "wss://localhost", "http://localhost", "wss://localhost", "wss://localhost")
            }), fact);
            return client;
        }

        [Test]
        public async Task ValidateUnifiedApiCalls()
        {
            var tester = new SocketRequestValidator<KrakenSocketClient>("Socket/UnifiedApi", "result");

            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.PlaceOrderAsync(
                SymbolClass.Spot, "ETH/USDT", OrderSide.Buy, OrderType.Limit, 1.5m, price: 2000, clientOrderId: "client-123"), "PlaceOrder");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.PlaceOrderAsync(
                SymbolClass.Derivatives, "PF_XBTUSD", OrderSide.Sell, OrderType.Limit, 0.0001m, price: 50000,
                timeInForce: TimeInForce.IOC, reduceOnly: true, clientOrderId: "6d1b345e-2821-40e2-ad83-4ecb18a06876"), "DerivativesLimit");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.EditOrderAsync(
                SymbolClass.Spot, "OLUMT4-UTEGU-ZYM7E9", null, price: 2010), "EditOrder");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.CancelOrderAsync(
                SymbolClass.Spot, orderIds: ["OLUMT4-UTEGU-ZYM7E9"]), "CancelOrder");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.CancelOrderAsync(
                SymbolClass.Derivatives, clientOrderIds: ["client-123"]), "CancelByClientId");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.CancelAllOrdersAsync(
                SymbolClass.Derivatives), "CancelAllOrders");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.CancelAllOrdersAfterAsync(
                SymbolClass.Spot, TimeSpan.FromSeconds(60)), "CancelAllOrdersAfter");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.SetLeverageAsync(
                "PF_XBTUSD", 5m), "FixedLeverage");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.SetLeverageAsync(
                "PF_XBTUSD", null), "CrossMargin");
        }

        [Test]
        public async Task ValidateUnifiedCancelMultipleOrders()
        {
            var tester = new SocketRequestValidator<KrakenSocketClient>("Socket/UnifiedApi", "result");
            await tester.ValidateAsync(CreateClient(), client => client.UnifiedApi.Trading.CancelOrderAsync(
                SymbolClass.Spot, orderIds: ["OLUMT4-UTEGU-ZYM7E9", "OM5CRX-N2HAL-GFGWE9"]), "CancelMultipleOrders");
        }

        [Test]
        public async Task UnifiedEditOrderSendsTokenAndOrderId()
        {
            const string orderId = "OLUMT4-UTEGU-ZYM7E9";
            using var client = CreateClient();
            var socket = TestHelpers.ConfigureSocketClient(client, "wss://localhost/v2/private");
            var sent = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            socket.OnMessageSend += message => sent.TrySetResult(message);

            var query = client.UnifiedApi.Trading.EditOrderAsync(SymbolClass.Spot, orderId, null, price: 2010);
            using var request = JsonDocument.Parse(await sent.Task.WaitAsync(TimeSpan.FromSeconds(5)));
            var requestId = request.RootElement.GetProperty("req_id").GetInt64();
            socket.InvokeMessage(JsonSerializer.Serialize(new
            {
                method = "amend_order", req_id = requestId, success = true, result = new { order_id = orderId }
            }));
            Assert.That((await query).Success, Is.True);

            var parameters = request.RootElement.GetProperty("params");
            using (Assert.EnterMultipleScope())
            {
                Assert.That(parameters.TryGetProperty("token", out var token) ? token.GetString() : null, Is.EqualTo("123"), "token");
                Assert.That(parameters.TryGetProperty("order_id", out var id) ? id.GetString() : null, Is.EqualTo(orderId), "order_id");
            }
        }

        [Test]
        public async Task ValidateExchangeApiCalls()
        {
            var tester = new SocketRequestValidator<KrakenSocketClient>("Socket/SpotApi");

            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.PlaceOrderAsync("ETH/USDT", OrderSide.Buy, OrderType.Limit, 1), "PlaceOrder", nestedJsonProperty: "result", ignoreProperties: [ ]);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.PlaceMultipleOrdersAsync("ETH/USDT", new[] { new KrakenSocketOrderRequest() }), "PlaceMultipleOrders", nestedJsonProperty: "result", skipResponseValidation: true);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.EditOrderAsync("123"), "EditOrder", nestedJsonProperty: "result", ignoreProperties: [ ]);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.ReplaceOrderAsync("123"), "ReplaceOrder", nestedJsonProperty: "result", ignoreProperties: [ ]);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.CancelOrdersAsync(["123", "456"]), "CancelOrders", nestedJsonProperty: "result", ignoreProperties: [ ], skipResponseValidation: true);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.CancelAllOrdersAsync(), "CancelAllOrders", nestedJsonProperty: "result", ignoreProperties: [ ]);
            await tester.ValidateAsync(CreateClient(), client => client.SpotApi.CancelAllOrdersAfterAsync(TimeSpan.Zero), "CancelAllOrdersAfter", nestedJsonProperty: "result", ignoreProperties: [ ]);
        }
    }
}
