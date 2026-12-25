using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This object should be used only for Splitpay transactions. It is an array containing the linked accounts and the amount shared with each. You must include either amount or percent. However, you cannot include both values.</summary>
public class Splitpay
{
    /// <summary>This is the ID of the linked account. This account must already be linked to the merchant account.</summary>
    [JsonProperty("linkedAccount")]
    public string? LinkedAccount { get; set; }

    /// <summary>This is the amount to transfer to the linked account in minor currency units. The total amount to all linked accounts cannot exceed the transaction total.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>This is the percentage of the total transaction amount to transfer to that account. The total percentage to all linked accounts cannot exceed 100%.</summary>
    [JsonProperty("percent")]
    public long? Percent { get; set; }
}
