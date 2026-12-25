using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the billing cycle information for recurring payments. |REQUIRED|CONDITION |-|- |Conditional|Mandatory if authenticationPurpose = INSTALMENT_TRANSACTION or RECURRING_TRANSACTION</summary>
public class BillingCycle
{
    /// <summary>Frequency of the recurring payment</summary>
    [JsonProperty("frequency")]
    public long? Frequency { get; set; }

    /// <summary>Date when the recurring payment will end</summary>
    [JsonProperty("endDate")]
    public string? EndDate { get; set; }
}
