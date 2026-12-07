using Kraken.Net.Interfaces.Clients;
using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;

namespace Kraken.Net.SymbolOrderBooks
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public class KrakenClientOrderBookFactory : ClientOrderBookFactory, IClientOrderBookFactory
    {
        /// <summary>
        /// ctor
        /// </summary>
        public KrakenClientOrderBookFactory(ILoggerFactory logger, IKrakenSharedApiClient api) : base(logger, api)
        {
        }

        /// <inheritdoc />
        public override IClientOrderBook Create(SharedSymbol symbol, int? levels = null, ExchangeParameters? exchangeParameters = null)
        {
            if (symbol.TradingMode == TradingMode.Spot)
            {
                var config = new BookConfig(levels ?? 1000, levels)
                {
                    StrictLevels = true
                };
                return Create(symbol, config, exchangeParameters);
            }
            else
            {
                var config = new BookConfig(levels, levels);
                return Create(symbol, config, exchangeParameters);
            }
        }
    }
}
