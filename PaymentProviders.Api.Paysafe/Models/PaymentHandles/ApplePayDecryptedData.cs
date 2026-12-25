using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of ApplePay Payment token returned by Apple Pay JS</summary>
public class ApplePayDecryptedData
{
    /// <summary>The Device PAN of the ApplePay card</summary>
    [JsonProperty("applicationPrimaryAccountNumber")]
    public string? ApplicationPrimaryAccountNumber { get; set; }

    /// <summary>The expiration date</summary>
    [JsonProperty("applicationExpirationDate")]
    public string? ApplicationExpirationDate { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>The transaction amount</summary>
    [JsonProperty("transactionAmount")]
    public string? TransactionAmount { get; set; }

    /// <summary>The cardholder's name</summary>
    [JsonProperty("cardholderName")]
    public string? CardholderName { get; set; }

    /// <summary>The device manufacturer identifier</summary>
    [JsonProperty("deviceManufacturerIdentifier")]
    public string? DeviceManufacturerIdentifier { get; set; }

    [JsonProperty("paymentDataType")]
    public string? PaymentDataType { get; set; }

    /// <summary>Decrypted payment data for Apple Pay</summary>
    [JsonProperty("paymentData")]
    public ApplePayDecryptedTokenPaymentData? PaymentData { get; set; }
}
