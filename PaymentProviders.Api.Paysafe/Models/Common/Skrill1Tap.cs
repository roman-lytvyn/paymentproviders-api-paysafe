using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the skrill 1-Tap account used for the transaction.</summary>
public class Skrill1Tap
{
    /// <summary>Unique ID of the user which is used to identify to account and user in subsequent calls</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>This is a description to be shown on the Skrill payment page in the logo area if there is no logo url parameter. If no value is submitted and there is no logo, the pay_to_email value is shown as the recipient of the payment</summary>
    [JsonProperty("recipientDescription")]
    public string? RecipientDescription { get; set; }

    /// <summary>This acts as an upper limit, any subsequent transactions for this subscription cannot be more than the maxAmount set</summary>
    [JsonProperty("maxAmount")]
    public long? MaxAmount { get; set; }
}
