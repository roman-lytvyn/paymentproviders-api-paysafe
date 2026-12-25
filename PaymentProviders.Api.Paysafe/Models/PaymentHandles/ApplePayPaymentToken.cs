using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The Apple Pay payment token containing encrypted payment credentials</summary>
public class ApplePayPaymentToken
{
    /// <summary>This object contains the user's payment credentials</summary>
    [JsonProperty("token")]
    public ApplePayTokenData? Token { get; set; }

    /// <summary>The billing contact provided by the user for this transaction in Apple Pay wallet</summary>
    [JsonProperty("billingContact")]
    public ApplePayBillingContact? BillingContact { get; set; }
}
