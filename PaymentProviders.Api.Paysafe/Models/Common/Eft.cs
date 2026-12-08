using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the EFT account to be used for the transaction.</summary>
public class Eft
{
    /// <summary>This is the name of the customer or company.</summary>
    [JsonProperty("accountHolderName")]
    public string? AccountHolderName { get; set; }

    /// <summary>This is the bank account number.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>This is the 5-digit transit number of the customer's bank branch.</summary>
    [JsonProperty("transitNumber")]
    public string? TransitNumber { get; set; }

    /// <summary>This is the 3-digit institution ID of the customer's bank branch.</summary>
    [JsonProperty("institutionId")]
    public string? InstitutionId { get; set; }

    /// <summary>It contains only last 2 digits of bank account.</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
