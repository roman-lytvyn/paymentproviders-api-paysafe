using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details about purchased gift cards</summary>
public class PurchasedGiftCardDetails
{
    /// <summary>Amount of the gift card in minor units\\</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Number of gift cards purchased</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
