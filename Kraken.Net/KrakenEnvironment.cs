using Kraken.Net.Objects;

namespace Kraken.Net
{
    /// <summary>
    /// Kraken environments
    /// </summary>
    public class KrakenEnvironment : TradeEnvironment
    {
        /// <summary>
         /// Spot Rest client address
         /// </summary>
        public string SpotRestBaseAddress { get; }

        /// <summary>
        /// Base address for socket API
        /// </summary>
        public string SpotSocketPublicAddress { get; }

        /// <summary>
        /// Socket base address for the private API
        /// </summary>
        public string SpotSocketPrivateAddress { get; }

        /// <summary>
        /// Futures Rest client address
        /// </summary>
        public string FuturesRestBaseAddress { get; }

        /// <summary>
        /// Futures Socket client address
        /// </summary>
        public string FuturesSocketBaseAddress { get; }

        /// <summary>
        /// Unified Socket client address
        /// </summary>
        public string UnifiedSocketBaseAddress { get; }

        internal KrakenEnvironment(string name,
            string spotRestBaseAddress,
            string spotSocketPublicAddress,
            string spotSocketPrivateAddress,
            string futuresRestBaseAddress,
            string futuresSocketBaseAddress,
            string unifiedSocketAddress) : base(name)
        {
            SpotRestBaseAddress = spotRestBaseAddress;
            SpotSocketPublicAddress = spotSocketPublicAddress;
            SpotSocketPrivateAddress = spotSocketPrivateAddress;
            FuturesRestBaseAddress = futuresRestBaseAddress;
            FuturesSocketBaseAddress = futuresSocketBaseAddress;
            UnifiedSocketBaseAddress = unifiedSocketAddress;
        }

        /// <summary>
        /// ctor for DI, use <see cref="CreateCustom"/> for creating a custom environment
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public KrakenEnvironment() : base(TradeEnvironmentNames.Live)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        { }

        /// <summary>
        /// Get the Kraken environment by name
        /// </summary>
        public static KrakenEnvironment? GetEnvironmentByName(string? name)
         => name switch
         {
             TradeEnvironmentNames.Live => Live,
             "" => Live,
             null => Live,
             _ => default
         };

        /// <summary>
        /// Available environment names
        /// </summary>
        /// <returns></returns>
        public static string[] All => [Live.Name];

        /// <summary>
        /// Live environment
        /// </summary>
        public static KrakenEnvironment Live { get; }
            = new KrakenEnvironment(TradeEnvironmentNames.Live,
                                   KrakenApiAddresses.Default.SpotRestClientAddress,
                                   KrakenApiAddresses.Default.SpotSocketPublicAddress,
                                   KrakenApiAddresses.Default.SpotSocketPrivateAddress,
                                   KrakenApiAddresses.Default.FuturesRestClientAddress,
                                   KrakenApiAddresses.Default.FuturesSocketClientAddress,
                                   KrakenApiAddresses.Default.UnifiedSocketClientAddress);

        /// <summary>
        /// Create a custom environment
        /// </summary>
        public static KrakenEnvironment CreateCustom(
                        string name,
                        string spotRestAddress,
                        string spotSocketPublicAddress,
                        string spotSocketPrivateAddress,
                        string futuresRestAddress,
                        string futuresSocketAddress,
                        string unifiedSocketAddress)
            => new KrakenEnvironment(name, spotRestAddress, spotSocketPublicAddress, spotSocketPrivateAddress, futuresRestAddress, futuresSocketAddress, unifiedSocketAddress);
    }
}
