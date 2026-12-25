using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This are the bank details which requires in case of enrollment/payments/payouts.</summary>
public class AchBankAccount
{
    /// <summary>The id of this bank resource</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The customers bank account name</summary>
    [JsonProperty("bankName")]
    public string? BankName { get; set; }

    /// <summary>The corresponding registrationId associated with this bank account</summary>
    [JsonProperty("registrationId")]
    public string? RegistrationId { get; set; }

    /// <summary>The routing number of the bank</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>The customers bank account number</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>The last digits of bank account number</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    /// <summary>The unique token associated with this bank account</summary>
    [JsonProperty("paymentToken")]
    public string? PaymentToken { get; set; }

    /// <summary>The unique token associated with this bank account</summary>
    [JsonProperty("paymentHandleToken")]
    public string? PaymentHandleToken { get; set; }
}
