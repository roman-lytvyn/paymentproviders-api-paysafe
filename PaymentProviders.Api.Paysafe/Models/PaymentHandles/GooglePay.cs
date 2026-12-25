using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Google Pay payment details</summary>
public class GooglePay
{
    /// <summary>Google Pay payment token</summary>
    [JsonProperty("googlePayPaymentToken")]
    public GooglePayPaymentToken? GooglePayPaymentToken { get; set; }
}
