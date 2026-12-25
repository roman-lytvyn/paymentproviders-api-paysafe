using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the sepa account used for the transaction.</summary>
public class Sepa
{
    /// <summary>This is an alias for this bank account.</summary>
    [JsonProperty("nickName")]
    public string? NickName { get; set; }

    /// <summary>This is the name of the customer or company that owns the bank account.</summary>
    [JsonProperty("accountHolderName")]
    public string? AccountHolderName { get; set; }

    /// <summary>This is the Bank Identifier Code for the consumer's bank account.</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }

    /// <summary>This is the International Bank Account Number for the costumer's bank account.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Customer bank's mandate details for recurring payments</summary>
    [JsonProperty("mandate")]
    public Mandate? Mandate { get; set; }

    /// <summary>These are the last two digits of the iban.</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }
}
