using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>3D Secure authentication details. You need to send this object when you want to process CARD transaction with 3DS. Required if account is enabled for 3DS.</summary>
public class ThreeDs
{
    /// <summary>The unique ID returned in the response</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Fully qualified URL of the merchant's commercial or customer care website</summary>
    [JsonProperty("merchantUrl")]
    public string? MerchantUrl { get; set; }

    [JsonProperty("deviceChannel")]
    public string? DeviceChannel { get; set; }

    [JsonProperty("requestorChallengePreference")]
    public string? RequestorChallengePreference { get; set; }

    [JsonProperty("messageCategory")]
    public string? MessageCategory { get; set; }

    [JsonProperty("authenticationPurpose")]
    public string? AuthenticationPurpose { get; set; }

    [JsonProperty("transactionIntent")]
    public string? TransactionIntent { get; set; }

    /// <summary>Indicator representing whether to call authenticate endpoint or not</summary>
    [JsonProperty("process")]
    public bool? Process { get; set; }

    /// <summary>UUID used with device fingerprinting</summary>
    [JsonProperty("deviceFingerprintingId")]
    public string? DeviceFingerprintingId { get; set; }

    /// <summary>Maximum number of authorizations for instalment payment</summary>
    [JsonProperty("maxAuthorizationsForInstalmentPayment")]
    public long? MaxAuthorizationsForInstalmentPayment { get; set; }

    /// <summary>Indicates whether the 3DS Requestor has experienced suspicious activity on the cardholder account</summary>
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

    /// <summary>Date and time of the transaction</summary>
    [JsonProperty("txnTime")]
    public string? TxnTime { get; set; }

    /// <summary>Date and time of the initial purchase. Note: This element is required only if messageCategory=NON_PAYMENT and authenticationPurpose=INSTALMENT_TRANSACTION or RECURRING_TRANSACTION</summary>
    [JsonProperty("initialPurchaseTime")]
    public string? InitialPurchaseTime { get; set; }

    /// <summary>Details of the billing cycle information for recurring payments. |REQUIRED|CONDITION |-|- |Conditional|Mandatory if authenticationPurpose = INSTALMENT_TRANSACTION or RECURRING_TRANSACTION</summary>
    [JsonProperty("billingCycle")]
    public BillingCycle? BillingCycle { get; set; }

    /// <summary>Details about the customer's browser.</summary>
    [JsonProperty("browserDetails")]
    public BrowserDetails? BrowserDetails { get; set; }

    /// <summary>Order details for 3DS authentication</summary>
    [JsonProperty("orderItemDetails")]
    public OrderItemDetails? OrderItemDetails { get; set; }

    /// <summary>Details about purchased gift cards</summary>
    [JsonProperty("purchasedGiftCardDetails")]
    public PurchasedGiftCardDetails? PurchasedGiftCardDetails { get; set; }

    /// <summary>User account details from the merchant website for 3DS authentication</summary>
    [JsonProperty("userAccountDetails")]
    public UserAccountDetails? UserAccountDetails { get; set; }

    /// <summary>Shipping usage information</summary>
    [JsonProperty("shippingDetailsUsage")]
    public ShippingDetailsUsage? ShippingDetailsUsage { get; set; }

    /// <summary>Travel-related details for the transaction</summary>
    [JsonProperty("travelDetails")]
    public TravelDetails? TravelDetails { get; set; }

    /// <summary>Cardholder login information for 3DS authentication</summary>
    [JsonProperty("userLogin")]
    public UserLogin? UserLogin { get; set; }

    /// <summary>Information about electronic delivery of goods or services</summary>
    [JsonProperty("electronicDelivery")]
    public ElectronicDelivery? ElectronicDelivery { get; set; }
}
