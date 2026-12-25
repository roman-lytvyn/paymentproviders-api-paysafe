using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the bacs account to be used for the transaction.</summary>
public class Bacs
{
    /// <summary>This is an alias for this bank account.</summary>
    [JsonProperty("nickName")]
    public string? NickName { get; set; }

    /// <summary>This is the name of the customer or company that owns the bank account.</summary>
    [JsonProperty("accountHolderName")]
    public string? AccountHolderName { get; set; }

    /// <summary>This is the bank account number.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>This is the 6-digit sort code that identifies the financial institution and branch of the customer's bank.</summary>
    [JsonProperty("sortCode")]
    public string? SortCode { get; set; }

    /// <summary>Customer bank's mandate details for recurring payments</summary>
    [JsonProperty("mandate")]
    public Mandate? Mandate { get; set; }

    /// <summary>These are the last two digits of the account number.</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
