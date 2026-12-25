using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Request to create a payment handle for tokenizing payment information</summary>
public class PaymentHandleRequest
{
    /// <summary>The merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    /// <summary>This validates that this request is not a duplicate. A duplicate request is when the merchantRefNum has already been used in a previous request within the past 90 days.</summary>
    [JsonProperty("dupCheck")]
    public bool? DupCheck { get; set; }

    /// <summary>Required if you have more than one account configured for the same payment method and currency</summary>
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    /// <summary>The amount of the request in minor units (e.g., $10.99 = 1099)</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>merchantAccountId determines which of your accounts with Paysafe should be debited or credited for this transaction. It gives you greater control over how you manage your Paysafe balances. Currently, this field is conditional; it should be left null in all cases, except when all the following conditions are met: - You are executing a payout to a Skrill wallet that might not be registered (i.e. the payee may not already have a Skrill wallet ). - You must populate this field if these conditions are met. Note: Only applicable for SKRILL SCT.</summary>
    [JsonProperty("merchantAccountId")]
    public string? MerchantAccountId { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>Card information.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>Apple Pay payment method information for processing payments through the Paysafe platform. This contains all necessary information to process an Apple Pay transaction, including the payment token from Apple and optional billing information.</summary>
    [JsonProperty("applePay")]
    public ApplePay? ApplePay { get; set; }

    /// <summary>Google Pay payment details</summary>
    [JsonProperty("googlePay")]
    public GooglePay? GooglePay { get; set; }

    /// <summary>Customer's billing details. You must send billingDetails if AVS (Address verification) is enabled. In 3DS flow, it is recommended to send billingDetails to improve acceptance rate.</summary>
    [JsonProperty("billingDetails")]
    public BillingDetails? BillingDetails { get; set; }

    /// <summary>Shipping details for the transaction</summary>
    [JsonProperty("shippingDetails")]
    public ShippingDetails? ShippingDetails { get; set; }

    /// <summary>Customer profile information - required for fundingTransaction in CARD payments, VIP Preferred, Play+ Registration, and paysafecard Payout</summary>
    [JsonProperty("profile")]
    public Profile? Profile { get; set; }

    /// <summary>Merchant details for the transaction.</summary>
    [JsonProperty("merchantDescriptor")]
    public MerchantDescriptor? MerchantDescriptor { get; set; }

    /// <summary>The customer's IP address</summary>
    [JsonProperty("customerIp")]
    public string? CustomerIp { get; set; }

    /// <summary>URL endpoints to redirect the customer after a redirection to an alternative payment or 3D Secure site</summary>
    [JsonProperty("returnLinks")]
    public List<ReturnLink>? ReturnLinks { get; set; }

    /// <summary>3D Secure authentication details. You need to send this object when you want to process CARD transaction with 3DS. Required if account is enabled for 3DS.</summary>
    [JsonProperty("threeDs")]
    public ThreeDs? ThreeDs { get; set; }

    /// <summary>List of mandates associated with the payment handle. This is the identifier of the mandate in the banking system.</summary>
    [JsonProperty("mandates")]
    public List<Mandate>? Mandates { get; set; }

    /// <summary>3D Secure authentication details for card transactions when using your own 3D Secure service provider</summary>
    [JsonProperty("authentication")]
    public CardAuthentication? Authentication { get; set; }

    /// <summary>An existing Customer Payment Handle from which the payment instrument and profile details are retrieved</summary>
    [JsonProperty("paymentHandleTokenFrom")]
    public string? PaymentHandleTokenFrom { get; set; }

    [JsonProperty("transactionIntent")]
    public string? TransactionIntent { get; set; }

    /// <summary>These are the details of the customer used for the transaction.</summary>
    [JsonProperty("skrill")]
    public Skrill? Skrill { get; set; }

    /// <summary>Neteller details to be used for the request.</summary>
    [JsonProperty("neteller")]
    public Neteller? Neteller { get; set; }

    /// <summary>These are the details of the paysafecash account used for the transaction.</summary>
    [JsonProperty("paysafecash")]
    public Paysafecash? Paysafecash { get; set; }

    /// <summary>These are the details of the paysafecard used for the transaction.</summary>
    [JsonProperty("paysafecard")]
    public Paysafecard? Paysafecard { get; set; }

    /// <summary>These are the details of the PayPal account used for the transaction.</summary>
    [JsonProperty("payPal")]
    public Paypal? PayPal { get; set; }

    /// <summary>Venmo.</summary>
    [JsonProperty("venmo")]
    public Venmo? Venmo { get; set; }

    /// <summary>These are the details of the vip preferred account used for the transaction.</summary>
    [JsonProperty("vippreferred")]
    public Vippreferred? Vippreferred { get; set; }

    /// <summary>Mazooma details to be used for the transaction.</summary>
    [JsonProperty("mazooma")]
    public Mazooma? Mazooma { get; set; }

    /// <summary>These are the details of the Play+ (Sightline) used for the transaction.</summary>
    [JsonProperty("sightline")]
    public Sightline? Sightline { get; set; }

    /// <summary>This object should be used only for pay by bank transactions.</summary>
    [JsonProperty("payByBank")]
    public PayByBank? PayByBank { get; set; }

    /// <summary>Details of the interac E-Transfer used for the transaction.</summary>
    [JsonProperty("interacETransfer")]
    public Interac? InteracETransfer { get; set; }

    /// <summary>These are the details of the rapid transfer used for the transaction.</summary>
    [JsonProperty("rapidTransfer")]
    public RapidTransfer? RapidTransfer { get; set; }

    /// <summary>These are the details of the skrill 1-Tap account used for the transaction.</summary>
    [JsonProperty("skrill1Tap")]
    public Skrill1Tap? Skrill1Tap { get; set; }

    /// <summary>Details of the ach account to be used for the transaction.</summary>
    [JsonProperty("ach")]
    public Ach? Ach { get; set; }

    /// <summary>Details of the EFT account to be used for the transaction.</summary>
    [JsonProperty("eft")]
    public Eft? Eft { get; set; }

    /// <summary>Details of the bacs account to be used for the transaction.</summary>
    [JsonProperty("bacs")]
    public Bacs? Bacs { get; set; }

    /// <summary>These are the details of the sepa account used for the transaction.</summary>
    [JsonProperty("sepa")]
    public Sepa? Sepa { get; set; }

    /// <summary>SafetyPayCash.</summary>
    [JsonProperty("safetyPayCash")]
    public SafetyPayCash? SafetyPayCash { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}
