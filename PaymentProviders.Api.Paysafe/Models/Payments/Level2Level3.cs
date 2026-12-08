using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Level 2 and Level 3 (L2/L3) credit card processing refers to certain B2B card transactions for which the merchant might be eligible for lower credit card interchange rates. The lower rates may be available for merchants who provide more detailed information when processing card-not-present transactions. In order to be eligible for L2/L3 transactions: - Your merchant account must be properly configured by Paysafe. - The BIN of the credit card used for the transaction must be eligible – typically, these are government-issued credit cards. Note: Not all processing gateways support this parameter. Contact your account manager for more information.</summary>
public class Level2Level3
{
    /// <summary>This indicates whether or not local tax is exempted for the request. If set to true, then the localTaxAmount parameter will be ignored. Note: This value defaults to false</summary>
    [JsonProperty("exemptLocalTax")]
    public bool? ExemptLocalTax { get; set; }

    /// <summary>This is the local sales tax applied to the purchase, in minor units</summary>
    [JsonProperty("localTaxAmount")]
    public long? LocalTaxAmount { get; set; }

    /// <summary>This is the national tax included in the transaction amount, in minor units</summary>
    [JsonProperty("nationalTaxAmount")]
    public long? NationalTaxAmount { get; set; }

    /// <summary>This is the freight or shipping cost included in the transaction amount, in minor units</summary>
    [JsonProperty("freightAmount")]
    public long? FreightAmount { get; set; }

    /// <summary>This is the duty associated with the import of the purchased goods, in minor units</summary>
    [JsonProperty("dutyAmount")]
    public long? DutyAmount { get; set; }

    /// <summary>This is the postal/zip code of the address to which the purchased goods will be delivered. This field can be identical to the shipFromZip if the customer is present and takes immediate possession of the goods</summary>
    [JsonProperty("destinationZip")]
    public string? DestinationZip { get; set; }

    /// <summary>This is the country to which the goods are being shipped</summary>
    [JsonProperty("destinationCountry")]
    public string? DestinationCountry { get; set; }

    /// <summary>This is the postal/zip code of the address from which the purchased goods are being shipped</summary>
    [JsonProperty("shipFromZip")]
    public string? ShipFromZip { get; set; }

    /// <summary>This is more detailed information about the items that are being purchased for Level2Level3 merchants. This class is typically used for creating detailed receipts or invoices that include itemized purchases, taxes and total costs.</summary>
    [JsonProperty("lineItems")]
    public LineItems? LineItems { get; set; }
}
