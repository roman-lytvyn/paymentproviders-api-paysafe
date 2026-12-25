using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This is the payment data object generated from the Android device for Google Pay</summary>
public class GooglePayDecryptedToken
{
    /// <summary>Gateway merchant identifier</summary>
    [JsonProperty("gatewayMerchantId")]
    public string? GatewayMerchantId { get; set; }

    /// <summary>Message identifier</summary>
    [JsonProperty("messageId")]
    public string? MessageId { get; set; }

    /// <summary>Message expiration timestamp</summary>
    [JsonProperty("messageExpiration")]
    public string? MessageExpiration { get; set; }

    /// <summary>Payment method details from decrypted Google Pay token</summary>
    [JsonProperty("paymentMethodDetails")]
    public GooglePayDecryptedTokenPaymentMethodDetails? PaymentMethodDetails { get; set; }
}
