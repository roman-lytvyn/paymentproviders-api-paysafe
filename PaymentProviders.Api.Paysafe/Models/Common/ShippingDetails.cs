using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Shipping details for the transaction</summary>
public class ShippingDetails
{
    [JsonProperty("shipMethod")]
    public string? ShipMethod { get; set; }

    /// <summary>Name of the recipient</summary>
    [JsonProperty("recipientName")]
    public string? RecipientName { get; set; }

    /// <summary>Street address</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Additional street address information</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    /// <summary>City</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>State or province</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Two-letter ISO country code</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Postal code</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>Phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
