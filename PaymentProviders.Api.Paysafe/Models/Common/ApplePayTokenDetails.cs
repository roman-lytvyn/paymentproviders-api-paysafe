using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Apple Pay token information. Returned when the stored payment method is an Apple Pay token and token_type is APPLE_PAY.</summary>
public class ApplePayTokenDetails
{
    /// <summary>The first 6 digits of the Apple Pay's DPAN (Device Primary Account Number) - Bank Identification Number (BIN)</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>This is the last digits of the Apple Pay's token</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("expiry")]
    public CardExpiry? Expiry { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("subtype")]
    public string? Subtype { get; set; }
}
