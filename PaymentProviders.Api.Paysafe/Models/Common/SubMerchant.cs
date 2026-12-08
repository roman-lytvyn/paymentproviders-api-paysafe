using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information for Payment facilitator sub-merchant.</summary>
public class SubMerchant
{
    /// <summary>Field contains an identifier of the actual merchant</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Field contains the name of the actual merchant</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Field contains the phone number of the actual merchant</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Field contains the email address of the actual merchant</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Field contains the url address of the actual merchant</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Contains information for Payment facilitator sub-merchant address.</summary>
    [JsonProperty("address")]
    public SubMerchantAddress? Address { get; set; }
}
