using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Apple Pay payment method information for processing payments through the Paysafe platform. This contains all necessary information to process an Apple Pay transaction, including the payment token from Apple and optional billing information.</summary>
public class ApplePay
{
    /// <summary>The label displayed on the Apple Pay button. This text influences what users see during the Apple Pay flow. Recommended values: \"Buy with Apple Pay\", \"Pay with Apple Pay\", \"Donate with Apple Pay\"</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>Whether to request the billing address from the customer. Setting this to true will prompt the user to provide billing details during the Apple Pay checkout process.</summary>
    [JsonProperty("requestBillingAddress")]
    public bool? RequestBillingAddress { get; set; }

    /// <summary>The Apple Pay payment token containing encrypted payment credentials</summary>
    [JsonProperty("applePayPaymentToken")]
    public ApplePayPaymentToken? ApplePayPaymentToken { get; set; }

    /// <summary>The billing contact provided by the user for this transaction in Apple Pay wallet</summary>
    [JsonProperty("billingContact")]
    public ApplePayBillingContact? BillingContact { get; set; }
}
