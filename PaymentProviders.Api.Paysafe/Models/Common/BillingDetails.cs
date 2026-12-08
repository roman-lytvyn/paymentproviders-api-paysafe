using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Customer's billing details. You must send billingDetails if AVS (Address verification) is enabled. In 3DS flow, it is recommended to send billingDetails to improve acceptance rate.</summary>
public class BillingDetails
{
    /// <summary>This is the nickname the merchant has for the billing address.</summary>
    [JsonProperty("nickName")]
    public string? NickName { get; set; }

    /// <summary>This is the first line of the customer's street address.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>This is the first line of the street address.</summary>
    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    /// <summary>This is the second line of the street address, if required (e.g., apartment number).</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    /// <summary>The city of the billing address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The state or province of the billing address. - For Canada see Province Codes - For the United States see State Code</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The country of the billing address, in ISO 3166-1 alpha-2 format. See See Country Codes.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The zip or postal code of the billing address</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>The phone number associated with the billing address</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
