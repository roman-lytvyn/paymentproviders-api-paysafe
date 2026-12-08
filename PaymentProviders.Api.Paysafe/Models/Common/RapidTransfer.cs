using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the rapid transfer used for the transaction.</summary>
public class RapidTransfer
{
    /// <summary>Customer/end-user email id which will be the unique identifier of the user at Skrill end</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>Two-digit unique country code to identify the area of operation of bank account and currency. See Country codes</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
