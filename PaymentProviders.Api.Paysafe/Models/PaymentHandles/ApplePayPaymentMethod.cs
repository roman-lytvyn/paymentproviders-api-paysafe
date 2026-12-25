using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payment method parameter returned by Apple Pay JS</summary>
public class ApplePayPaymentMethod
{
    /// <summary>Display name property returned by Apple Pay JS</summary>
    [JsonProperty("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>Network property returned by Apple Pay JS</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }

    /// <summary>Type property returned by Apple Pay JS</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
