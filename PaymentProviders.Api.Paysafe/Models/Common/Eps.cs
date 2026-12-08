using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the customer used for the transaction.</summary>
public class Eps
{
    /// <summary>This is the bank identifier used by the PSP. This is to be provided by merchant.</summary>
    [JsonProperty("bankId")]
    public string? BankId { get; set; }

    /// <summary>This is the ID returned in the response of the Payments request. This is to be provided by merchant.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    /// <summary>This is the Subject line to use in the customer email. This is to be provided by merchant while making a payout.</summary>
    [JsonProperty("emailSubject")]
    public string? EmailSubject { get; set; }

    /// <summary>This is the message to use in the customer email. This is to be provided by merchant while making a payout.</summary>
    [JsonProperty("emailMessage")]
    public string? EmailMessage { get; set; }
}
