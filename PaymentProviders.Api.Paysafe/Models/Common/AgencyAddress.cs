using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The travel agency address.</summary>
public class AgencyAddress
{
    /// <summary>Address line of the agent selling the ticket</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Postal code of the agent selling the ticket</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>ISO Country code of agent selling the ticket</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }
}
