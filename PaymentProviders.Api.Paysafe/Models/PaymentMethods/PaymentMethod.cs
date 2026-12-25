using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Represents a payment method used for processing transactions. This class includes details such as the type of payment method, the currency code associated with the payment, and the account Id linked to the payment method.</summary>
public class PaymentMethod
{
    [JsonProperty("paymentMethod")]
    public string? PaymentMethodValue { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>Account Id in the Paysafe system</summary>
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }
}
