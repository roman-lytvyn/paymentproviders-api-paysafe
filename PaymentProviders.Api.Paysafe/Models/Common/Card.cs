using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Card information.</summary>
public class Card
{
    /// <summary>The card number used for the request</summary>
    [JsonProperty("cardNum")]
    public string? CardNum { get; set; }

    /// <summary>The card id returned in the response during save card flow</summary>
    [JsonProperty("cardId")]
    public string? CardId { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("cardExpiry")]
    public CardExpiry? CardExpiry { get; set; }

    /// <summary>The 3- or 4-digit security code that appears on the card following the card number</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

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

    /// <summary>The card issuing country</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
