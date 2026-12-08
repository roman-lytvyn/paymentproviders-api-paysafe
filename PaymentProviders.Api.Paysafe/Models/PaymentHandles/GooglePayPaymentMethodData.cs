using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payment method parameter of Google Pay Token</summary>
public class GooglePayPaymentMethodData
{
    /// <summary>A descriptive text</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Payment method information for Google Pay</summary>
    [JsonProperty("info")]
    public GooglePayPaymentMethodDataInfo? Info { get; set; }

    /// <summary>The tokenization data for Google Pay</summary>
    [JsonProperty("tokenizationData")]
    public GooglePayPaymentMethodDataTokenizationData? TokenizationData { get; set; }

    /// <summary>Type property of Google Pay Payment Method</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
