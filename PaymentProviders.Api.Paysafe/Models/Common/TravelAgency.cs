using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Information about the travel agency if the ticket was issued by a travel agency.</summary>
public class TravelAgency
{
    /// <summary>Code identifying travel agency if the ticket was issued by a travel agency</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Name of the travel agency</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The travel agency address.</summary>
    [JsonProperty("agencyAddress")]
    public AgencyAddress? AgencyAddress { get; set; }
}
