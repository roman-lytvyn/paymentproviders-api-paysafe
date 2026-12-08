using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the ach account to be used for the transaction.</summary>
public class Ach
{
    /// <summary>This is the name of the customer or company.</summary>
    [JsonProperty("accountHolderName")]
    public string? AccountHolderName { get; set; }

    [JsonProperty("payMethod")]
    public string? PayMethod { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    /// <summary>This is the bank account number.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>For USD accounts, this is the 9-digit routing number of the bank.</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>This is returned in response. It contains only last 2 digits of bank account.</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
