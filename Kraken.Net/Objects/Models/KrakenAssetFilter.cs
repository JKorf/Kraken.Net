using Kraken.Net.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kraken.Net.Objects.Models
{
    /// <summary>
    /// Asset filter
    /// </summary>
    public record KrakenAssetFilter
    {
        /// <summary>
        /// ["<c>asset</c>"] Asset
        /// </summary>
        [JsonPropertyName("asset")]
        public string Asset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>aclass</c>"] Asset class
        /// </summary>
        [JsonPropertyName("aclass")]
        public AssetClassExtended AssetClass { get; set; } 
    }
}
