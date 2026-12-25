using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the vip preferred account used for the transaction.</summary>
public class Vippreferred
{
    /// <summary>The is the consumer social security number (SSN). As it is sensitive data the consumerId will not be passed in the response. Last 4 digits will be passed as lastDigits</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>This is the registrationId of the consumer. You can pass the registrationId in place of consumerId in the setup option call</summary>
    [JsonProperty("registrationId")]
    public string? RegistrationId { get; set; }

    /// <summary>This is the bank token of the registered bank account. The bank token is returned in the Verification API response</summary>
    [JsonProperty("paymentHandleToken")]
    public string? PaymentHandleToken { get; set; }

    /// <summary>This are the bank details which requires in case of enrollment/payments/payouts.</summary>
    [JsonProperty("ach")]
    public AchBankAccount? Ach { get; set; }

    /// <summary>This contains all the registered ach bank accounts</summary>
    [JsonProperty("achBankAccounts")]
    public List<AchBankAccount>? AchBankAccounts { get; set; }
}
