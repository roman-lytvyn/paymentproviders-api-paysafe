using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the details of the customer used for the transaction.</summary>
public class Skrill
{
    /// <summary>This is the email address of the customer who is making or receiving the payment. This is to be provided by merchant. This is sent as \"pay_from_email\" to Skrill</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>Note:** Mandatory field for payout only. This is the Subject line to use in the customer email. This is to be provided by merchant while making a payout</summary>
    [JsonProperty("emailSubject")]
    public string? EmailSubject { get; set; }

    /// <summary>Note:** Mandatory field for payout. This is the message to use in the customer email. This is to be provided by merchant while making a payout</summary>
    [JsonProperty("emailMessage")]
    public string? EmailMessage { get; set; }

    /// <summary>This is a description to be shown on the Skrill payment page in the logo area if there is no logo url parameter. If no value is submitted and there is no logo, the pay_to_email value is shown as the recipient of the payment</summary>
    [JsonProperty("recipientDescription")]
    public string? RecipientDescription { get; set; }

    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>This is the URL of the logo that you would like to appear in the top right of the Skrill. The logo must be accessible via HTTPS or it will not be shown. The logo will be resized to fit. To avoid scaling distortion, the minimum size should be as follows: If the logo width is greater than height - at least 107px wide. If logo width is greater than height - at least 65px high. Avoid large images (much greater than 256 by 256px) to minimize the page loading time</summary>
    [JsonProperty("logoUrl")]
    public string? LogoUrl { get; set; }

    /// <summary>You can show additional details about the product in the More information section in the header</summary>
    [JsonProperty("detail1Description")]
    public string? Detail1Description { get; set; }

    /// <summary>The detail1Text is shown next to the detail1Description in the More Information section in the header of the payment form with the other payment details. The detail1Description combined with the detail1Text is shown in the more information field of the merchant account history CSV file</summary>
    [JsonProperty("detail1Text")]
    public string? Detail1Text { get; set; }

    /// <summary>This is Customer's country of residence</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
