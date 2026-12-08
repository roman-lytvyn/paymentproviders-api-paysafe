using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The tokenization data for Google Pay</summary>
public class GooglePayPaymentMethodDataTokenizationData
{
    /// <summary>This object contains the user's payment credentials</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Type property of Google Pay Payment Method</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>This is the payment data object generated from the Android device for Google Pay</summary>
    [JsonProperty("decryptedToken")]
    public GooglePayDecryptedToken? DecryptedToken { get; set; }
}
