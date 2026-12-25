using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the PayPal account used for the transaction.</summary>
public class Paypal
{
    /// <summary>The email address of the consumer or payer</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>A label that overrides the business name in the merchant's PayPal account on the PayPal checkout pages</summary>
    [JsonProperty("recipientDescription")]
    public string? RecipientDescription { get; set; }

    [JsonProperty("language")]
    public string? Language { get; set; }

    [JsonProperty("shippingPreference")]
    public string? ShippingPreference { get; set; }

    /// <summary>Note to be displayed on the PayPal page</summary>
    [JsonProperty("consumerMessage")]
    public string? ConsumerMessage { get; set; }

    /// <summary>Order description to display on PayPal page. If merchant does not set this field it defaults to 'Payment for order'</summary>
    [JsonProperty("orderDescription")]
    public string? OrderDescription { get; set; }

    [JsonProperty("recipientType")]
    public string? RecipientType { get; set; }
}
