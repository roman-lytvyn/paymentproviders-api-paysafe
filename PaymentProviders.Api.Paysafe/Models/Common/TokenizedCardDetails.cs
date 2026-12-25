using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Card information with tokenized card details including optional network token or Apple Pay details.</summary>
public class TokenizedCardDetails
{
    /// <summary>The card id returned in the response during save card flow</summary>
    [JsonProperty("cardId")]
    public string? CardId { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("cardExpiry")]
    public CardExpiry? CardExpiry { get; set; }

    /// <summary>The name of the cardholder</summary>
    [JsonProperty("holderName")]
    public string? HolderName { get; set; }

    [JsonProperty("cardType")]
    public string? CardType { get; set; }

    /// <summary>The last four digits of the card used for the request</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    /// <summary>The first 6 digits of the card Bank Identification Number (BIN)</summary>
    [JsonProperty("cardBin")]
    public string? CardBin { get; set; }

    [JsonProperty("cardCategory")]
    public string? CardCategory { get; set; }

    /// <summary>The card issuing country</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Holds network token fields.</summary>
    [JsonProperty("networkToken")]
    public NetworkToken? NetworkToken { get; set; }

    [JsonProperty("tokenType")]
    public string? TokenType { get; set; }

    /// <summary>Apple Pay token information. Returned when the stored payment method is an Apple Pay token and token_type is APPLE_PAY.</summary>
    [JsonProperty("applePay")]
    public ApplePayTokenDetails? ApplePay { get; set; }

    /// <summary>Google Pay token information. Returned when the stored payment method is a Google Pay token and token_type is GOOGLE_PAY.</summary>
    [JsonProperty("googlePay")]
    public GooglePayTokenDetails? GooglePay { get; set; }
}
