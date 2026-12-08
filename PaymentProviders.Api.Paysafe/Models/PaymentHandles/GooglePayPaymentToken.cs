using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Google Pay payment token</summary>
public class GooglePayPaymentToken
{
    /// <summary>Major API version. The value is 2 for this specification</summary>
    [JsonProperty("apiVersion")]
    public long? ApiVersion { get; set; }

    /// <summary>Minor API version. The value is 0 for this specification</summary>
    [JsonProperty("apiVersionMinor")]
    public long? ApiVersionMinor { get; set; }

    /// <summary>Payment method parameter of Google Pay Token</summary>
    [JsonProperty("paymentMethodData")]
    public GooglePayPaymentMethodData? PaymentMethodData { get; set; }
}
