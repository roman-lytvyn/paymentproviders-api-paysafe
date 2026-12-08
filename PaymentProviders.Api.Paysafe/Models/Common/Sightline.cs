using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the Play+ (Sightline) used for the transaction.</summary>
public class Sightline
{
    /// <summary>This is the Loyalty Membership Number unique to the customer to be enrolled with Play+ (Sightline). This is to be provided by the merchant. **Mandatory</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>This the customer's Social Security Number</summary>
    [JsonProperty("ssn")]
    public string? Ssn { get; set; }

    /// <summary>This the customer's last 4 digits of Social Security Number</summary>
    [JsonProperty("last4ssn")]
    public string? Last4ssn { get; set; }

    /// <summary>This the customer's last 4 digits of Social Security Number</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
