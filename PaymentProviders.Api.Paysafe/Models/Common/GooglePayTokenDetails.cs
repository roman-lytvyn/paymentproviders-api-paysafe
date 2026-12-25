using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Google Pay token information. Returned when the stored payment method is a Google Pay token and token_type is GOOGLE_PAY.</summary>
public class GooglePayTokenDetails
{
    /// <summary>The first 6 digits of the Google Pay's DPAN (Device Primary Account Number) - Bank Identification Number (BIN)</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>This is the last digits of the Apple Pay's token</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("expiry")]
    public CardExpiry? Expiry { get; set; }
}
