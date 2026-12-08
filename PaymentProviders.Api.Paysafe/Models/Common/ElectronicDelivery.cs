using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Information about electronic delivery of goods or services</summary>
public class ElectronicDelivery
{
    /// <summary>Whether the delivery is electronic</summary>
    [JsonProperty("isElectronicDelivery")]
    public bool? IsElectronicDelivery { get; set; }

    /// <summary>Email address for electronic delivery</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
