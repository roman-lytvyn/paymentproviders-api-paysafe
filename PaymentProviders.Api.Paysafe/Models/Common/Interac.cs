using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the interac E-Transfer used for the transaction.</summary>
public class Interac
{
    /// <summary>This is the merchant's unique identifier of the customer. Customer/end user email id or phone number, from whom money has to be collected</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>Default value is EMAIL. To pass mobile number we have to specify the type as PHONE. This is needed for deposit flow (not for withdrawal)</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>When customer is not registered for auto-deposit at interac online then Merchant has to pass \"question\" parameter. Mandatory in non-autodeposit withdrawal Payment Handle request flow</summary>
    [JsonProperty("question")]
    public string? Question { get; set; }

    /// <summary>When customer is not registered for auto-deposit at interac online then Merchant has to pass \"answer\" parameter. Mandatory in non-autodeposit withdrawal Payment Handle request flow\\</summary>
    [JsonProperty("answer")]
    public string? Answer { get; set; }

    [JsonProperty("transferType")]
    public string? TransferType { get; set; }

    /// <summary>Maximum amount that user can transfer</summary>
    [JsonProperty("maxAmount")]
    public long? MaxAmount { get; set; }

    [JsonProperty("fraudStatus")]
    public string? FraudStatus { get; set; }

    [JsonProperty("fraudType")]
    public string? FraudType { get; set; }

    /// <summary>It is the Payment Reference Number at interac E-Transfer</summary>
    [JsonProperty("paymentReference")]
    public string? PaymentReference { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Interac E-Transfer transaction expiry time in minutes</summary>
    [JsonProperty("paymentRefExpiryMinutes")]
    public long? PaymentRefExpiryMinutes { get; set; }
}
