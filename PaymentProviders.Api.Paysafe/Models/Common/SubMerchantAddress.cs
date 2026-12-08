using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information for Payment facilitator sub-merchant address.</summary>
public class SubMerchantAddress
{
    /// <summary>Field contains the street address of the actual merchant</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Field contains the city of the actual merchant</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>See Province Codes or State Codes for Canada or the United States. For other countries, see ISO 3166-2. For transactions with American Express cards, the state/province/region is mandatory.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>This is the country where the address is located. See Country Codes.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Field containing the postal code of the actual merchant</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
