using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payment method information for Google Pay</summary>
public class GooglePayPaymentMethodDataInfo
{
    /// <summary>Billing address for Google Pay</summary>
    [JsonProperty("billingAddress")]
    public GooglePayBillingAddress? BillingAddress { get; set; }

    /// <summary>Card details</summary>
    [JsonProperty("cardDetails")]
    public long? CardDetails { get; set; }

    /// <summary>This describes the type of card used for the request</summary>
    [JsonProperty("cardNetwork")]
    public string? CardNetwork { get; set; }
}
