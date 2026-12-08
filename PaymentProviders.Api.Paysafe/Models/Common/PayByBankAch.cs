using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This is an array containing a list of bank accounts that the consumer has linked in order to make Pay by Bank payments, along with additional information about those accounts</summary>
public class PayByBankAch
{
    /// <summary>This is a token representing an individual bank account that the consumer has linked in order to make Pay by Bank payments</summary>
    [JsonProperty("paymentHandleToken")]
    public string? PaymentHandleToken { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    /// <summary>This is the 9-digit routing number of the bank</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>This is returned in response. It contains only last 2 digits of bank account</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
