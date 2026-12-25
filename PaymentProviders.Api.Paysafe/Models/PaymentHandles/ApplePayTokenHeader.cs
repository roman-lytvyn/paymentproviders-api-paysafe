using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Header parameter of Apple Pay Token</summary>
public class ApplePayTokenHeader
{
    /// <summary>Returned by Apple Pay</summary>
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    /// <summary>Returned by Apple Pay</summary>
    [JsonProperty("ephemeralPublicKey")]
    public string? EphemeralPublicKey { get; set; }

    /// <summary>Returned by Apple Pay</summary>
    [JsonProperty("publicKeyHash")]
    public string? PublicKeyHash { get; set; }
}
