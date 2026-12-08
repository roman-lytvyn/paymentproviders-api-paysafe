using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The Sender is deemed to be the person or party who has the contractual relationship with the end customer. Note: In case of Visa Direct with use cases Account to Account, Wallet transfer or Funds Transfer, the sender name should be the same as the recipient name.</summary>
public class Sender
{
    /// <summary>Sender's first name.</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>Sender's last name.</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    /// <summary>This is the sender's account number, e.g., a loan agreement number or customer ID.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>This is the sender's address.</summary>
    [JsonProperty("address")]
    public SenderAddress? Address { get; set; }
}
