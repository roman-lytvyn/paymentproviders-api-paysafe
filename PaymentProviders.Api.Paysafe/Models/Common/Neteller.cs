using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Neteller details to be used for the request.</summary>
public class Neteller
{
    /// <summary>This is the email address of the customer who is making or receiving the payment. This is to be provided by merchant while making a payout</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>This is a description to be shown on the Skrill payment page in the logo area if there is no logo url parameter. If no value is submitted and there is no logo, the pay_to_email value is shown as the recipient of the payment</summary>
    [JsonProperty("recipientDescription")]
    public string? RecipientDescription { get; set; }

    /// <summary>Neteller logo url</summary>
    [JsonProperty("logoUrl")]
    public string? LogoUrl { get; set; }
}
