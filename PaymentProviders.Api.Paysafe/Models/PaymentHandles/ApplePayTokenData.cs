using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This object contains the user's payment credentials</summary>
public class ApplePayTokenData
{
    /// <summary>If you want to pass encrypted Apple Pay token then you must generate Payment Processing Certificate through Paysafe Optic Portal. If you want to pass decrypted Apple Pay token then you can skip Certificate generation through Paysafe Optic Portal. In case of encrypted token, include fields version, data, signature and header. In case of decrypted token, include field decryptedData.</summary>
    [JsonProperty("paymentData")]
    public ApplePayTokenPaymentData? PaymentData { get; set; }

    /// <summary>Payment method parameter returned by Apple Pay JS</summary>
    [JsonProperty("paymentMethod")]
    public ApplePayPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Transaction identifier parameter returned by Apple Pay JS</summary>
    [JsonProperty("transactionIdentifier")]
    public string? TransactionIdentifier { get; set; }
}
