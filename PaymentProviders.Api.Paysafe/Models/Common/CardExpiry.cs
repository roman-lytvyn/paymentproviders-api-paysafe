using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Card expiration details.</summary>
public class CardExpiry
{
    /// <summary>The expiry month of the card (1-12)</summary>
    [JsonProperty("month")]
    public long? Month { get; set; }

    /// <summary>The expiry year of the card (e.g., 2025)</summary>
    [JsonProperty("year")]
    public long? Year { get; set; }
}
