using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the paysafecash account used for the transaction.</summary>
public class Paysafecash
{
    /// <summary>This is the merchant's unique identifier of the customer. For security purposes, if any personal data is used (for example, customer's user name, email address, etc.), it has to be encrypted or hashed. Mandatory.</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>Payment can be restricted for a certain minimum consumer age (implicitly restricts payment to registered consumers only)</summary>
    [JsonProperty("minAgeRestriction")]
    public long? MinAgeRestriction { get; set; }

    [JsonProperty("kycLevelRestriction")]
    public string? KycLevelRestriction { get; set; }

    /// <summary>This is the code of the country to which the transaction will be restricted. See Country codes **Optional, length=2</summary>
    [JsonProperty("countryRestriction")]
    public string? CountryRestriction { get; set; }

    /// <summary>This is barcode expiration time in minutes at Paysafecash end. **Minimum: 5</summary>
    [JsonProperty("expirationTime")]
    public long? ExpirationTime { get; set; }
}
