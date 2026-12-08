using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>'The storedCredential object is used to identify [authorization requests] that use stored credentials for a consumer, in order to improve authorization rates and reduce fraud. Stored credentials can be used in two cases: - Using a payment token : An authorization request that uses a paymentToken from the [Customer Vault API] - Using a card number : An authorization request that uses a credit card number stored by the merchant. Notes: - If you use a paymentToken in the authorization request but do not include the storedCredential object, Paysafe will provide default information taken from Customer Vault data. - You cannot include both the storedCredential object and the recurring parameter in the same authorization request. Paysafe recommends using the storedCredential object. - The cvv parameter of the [card object] is required when the occurrence parameteris set to INITIAL. However, cvv is not required when the occurrence parameter is set to SUBSEQUENT. - The storedCredential object cannot be used for Apple Pay or Google Pay transactions.'</summary>
public class StoredCredential
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("occurrence")]
    public string? Occurrence { get; set; }

    /// <summary>'Id of the initial Recurring Payment transaction. This id should be stored from the auth response of the transaction indicated as initial with the following: type=RECURRING/TOPUP/ADHOC, occurrence=INITIAL. This reference should be provided when: - type = RECURRING and occurrence = SUBSEQUENT - type = TOPUP and occurrence = SUBSEQUENT - type = ADHOC and occurrence = SUBSEQUENT Note: This reference is a must to meet PSD 2 authentication process requirements for merchant initiated transactions successfully.'</summary>
    [JsonProperty("initialTransactionId")]
    public string? InitialTransactionId { get; set; }

    /// <summary>'Card Scheme Transaction Id of the initial payment transaction in the recurring plan when it was processed through external service provider. This reference should be provided only when: - type=RECURRING and occurrence=SUBSEQUENT - type=TOPUP and occurrence=SUBSEQUENT Note: This reference cannot be provided along with initialTransactionId. Expected format by scheme (examples): - Amex: 15 digits (for example, 012345678901234) - Mastercard: 9 characters + 4 digits + 2 spaces (for example, MCC9999991231 ) - Visa: 15 digits (for example, 306123456789012) '</summary>
    [JsonProperty("externalInitialTransactionId")]
    public string? ExternalInitialTransactionId { get; set; }
}
