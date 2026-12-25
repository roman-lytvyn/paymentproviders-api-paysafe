using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the current payment account of the cardholder</summary>
public class PaymentAccountDetails
{
    [JsonProperty("createdRange")]
    public string? CreatedRange { get; set; }

    /// <summary>Date that the cardholder opened the account with the 3DS Requestor (ISO 8601 format)</summary>
    [JsonProperty("createdDate")]
    public string? CreatedDate { get; set; }
}
