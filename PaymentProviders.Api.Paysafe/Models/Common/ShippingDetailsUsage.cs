using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Shipping usage information</summary>
public class ShippingDetailsUsage
{
    /// <summary>Whether the shipping name matches the cardholder name</summary>
    [JsonProperty("cardHolderNameMatch")]
    public bool? CardHolderNameMatch { get; set; }

    /// <summary>Date when the shipping address was first used the 3DS Requestor</summary>
    [JsonProperty("initialUsageDate")]
    public string? InitialUsageDate { get; set; }

    [JsonProperty("initialUsageRange")]
    public string? InitialUsageRange { get; set; }
}
