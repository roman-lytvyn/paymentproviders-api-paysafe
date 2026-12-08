using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payment method details from decrypted Google Pay token</summary>
public class GooglePayDecryptedTokenPaymentMethodDetails
{
    /// <summary>Authentication method used</summary>
    [JsonProperty("authMethod")]
    public string? AuthMethod { get; set; }

    /// <summary>The DPAN number</summary>
    [JsonProperty("pan")]
    public string? Pan { get; set; }

    /// <summary>Expiration month</summary>
    [JsonProperty("expirationMonth")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Expiration year</summary>
    [JsonProperty("expirationYear")]
    public long? ExpirationYear { get; set; }

    /// <summary>This field is required when authMethod is CRYPTOGRAM_3DS</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>The ECI indicator</summary>
    [JsonProperty("eciIndicator")]
    public string? EciIndicator { get; set; }
}
