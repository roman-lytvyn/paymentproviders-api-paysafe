using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>User account details from the merchant website for 3DS authentication</summary>
public class UserAccountDetails
{
    /// <summary>Number of attempts to add a card in the last 24 hours</summary>
    [JsonProperty("addCardAttemptsForLastDay")]
    public long? AddCardAttemptsForLastDay { get; set; }

    /// <summary>This is the date that the cardholder’s account with the 3DS Requestor was last changed. The ISO 8601 date format is expected, i.e., YYYY-MM-DD.</summary>
    [JsonProperty("changedDate")]
    public string? ChangedDate { get; set; }

    [JsonProperty("changedRange")]
    public string? ChangedRange { get; set; }

    /// <summary>This is the date when the cardholder opened the account with the 3DS Requestor. The ISO 8601 date format is expected, i.e., YYYY-MM-DD</summary>
    [JsonProperty("createdDate")]
    public string? CreatedDate { get; set; }

    [JsonProperty("createdRange")]
    public string? CreatedRange { get; set; }

    /// <summary>This is the date when the cardholder’s account was reset or the password was changed. The ISO 8601 date format is expected, i.e., YYYY-MM-DD.</summary>
    [JsonProperty("passwordChangedDate")]
    public string? PasswordChangedDate { get; set; }

    [JsonProperty("passwordChangedRange")]
    public string? PasswordChangedRange { get; set; }

    /// <summary>Whether the 3DS Requestor has experienced suspicious activity on the cardholder account</summary>
    [JsonProperty("suspiciousAccountActivity")]
    public bool? SuspiciousAccountActivity { get; set; }

    /// <summary>Transaction count for last 6 months</summary>
    [JsonProperty("totalPurchasesSixMonthCount")]
    public long? TotalPurchasesSixMonthCount { get; set; }

    /// <summary>Number of transactions in the previous day</summary>
    [JsonProperty("transactionCountForPreviousDay")]
    public long? TransactionCountForPreviousDay { get; set; }

    /// <summary>Number of transactions in the previous year</summary>
    [JsonProperty("transactionCountForPreviousYear")]
    public long? TransactionCountForPreviousYear { get; set; }

    /// <summary>Shipping usage information</summary>
    [JsonProperty("shippingDetailsUsage")]
    public ShippingDetailsUsage? ShippingDetailsUsage { get; set; }

    /// <summary>Cardholder login information for 3DS authentication</summary>
    [JsonProperty("userLogin")]
    public UserLogin? UserLogin { get; set; }

    /// <summary>Details of the current payment account of the cardholder</summary>
    [JsonProperty("paymentAccountDetails")]
    public PaymentAccountDetails? PaymentAccountDetails { get; set; }

    /// <summary>Previous authentication information used with current merchant, cardholder and card</summary>
    [JsonProperty("priorThreeDSAuthentication")]
    public PriorThreedsAuthentication? PriorThreeDSAuthentication { get; set; }

    /// <summary>Travel-related details for the transaction</summary>
    [JsonProperty("travelDetails")]
    public TravelDetails? TravelDetails { get; set; }
}
