using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Decrypted payment data for Apple Pay</summary>
public class ApplePayDecryptedTokenPaymentData
{
    /// <summary>The cryptogram for this payment. Required when paymentDataType is '3DSecure'</summary>
    [JsonProperty("onlinePaymentCryptogram")]
    public string? OnlinePaymentCryptogram { get; set; }

    /// <summary>The ECI indicator</summary>
    [JsonProperty("eciIndicator")]
    public string? EciIndicator { get; set; }

    /// <summary>Required when paymentDataType is 'EMV'</summary>
    [JsonProperty("emvData")]
    public string? EmvData { get; set; }
}
