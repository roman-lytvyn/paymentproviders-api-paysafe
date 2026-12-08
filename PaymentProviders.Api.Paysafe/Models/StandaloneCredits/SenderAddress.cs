using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This is the sender's address.</summary>
public class SenderAddress
{
    /// <summary>Sender's street address.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Sender's city.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Sender's state.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Sender's country.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Sender's postal code.</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
