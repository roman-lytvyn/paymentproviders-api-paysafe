using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Card details to be used for the transaction</summary>
public class UpdateCustomerRequestCard
{
    /// <summary>This is the card number</summary>
    [JsonProperty("cardNum")]
    public string? CardNum { get; set; }

    [JsonProperty("cardCategory")]
    public string? CardCategory { get; set; }

    /// <summary>This is the card id returned in the response during save card flow.</summary>
    [JsonProperty("cardId")]
    public string? CardId { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("cardExpiry")]
    public CardExpiry? CardExpiry { get; set; }

    /// <summary>This is the 3- or 4-digit security code that appears on the card following the card number.</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

    /// <summary>This is the name of the card holder. Note: Holder name must contain only Latin characters (English Alphabet), Space, Apostrophe('), Dot(.) or Hyphen(-). Unicode normalization is done.</summary>
    [JsonProperty("holderName")]
    public string? HolderName { get; set; }

    [JsonProperty("cardType")]
    public string? CardType { get; set; }

    /// <summary>These are the last four digits of the card used for the request</summary>
    [JsonProperty("lastDigits")]
    public string? LastDigits { get; set; }

    /// <summary>These are the first 6 digits of the card Bank Identification Number (BIN), for example: the first 6 digits of the card number.</summary>
    [JsonProperty("cardBin")]
    public string? CardBin { get; set; }

    /// <summary>This is the card issuing country</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
