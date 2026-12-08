using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This is more detailed information about the items that are being purchased for Level2Level3 merchants. This class is typically used for creating detailed receipts or invoices that include itemized purchases, taxes and total costs.</summary>
public class LineItems
{
    /// <summary>This is a description of the item(s) being purchased</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>This is the merchant-defined description code of the item being purchased.</summary>
    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    /// <summary>This is the quantity of the item. Note - Max 4 decimals is allowed</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>This is the unit price of the item being purchased, in minor units. The currency will be based on the account setting</summary>
    [JsonProperty("unitAmount")]
    public long? UnitAmount { get; set; }

    /// <summary>This is the tax rate used to calculate the tax amount. For example, if the tax rate is 10.5%, this value should be 10.5. Note - Max 2 decimals allowed</summary>
    [JsonProperty("taxRate")]
    public long? TaxRate { get; set; }

    /// <summary>This is the amount of any value-added taxes that can be associated with the purchased item, in minor units. The currency will be based on the account setting. Note - Our system will not validate the accuracy of this value. The merchant's application must calculate this value correctly</summary>
    [JsonProperty("taxAmount")]
    public long? TaxAmount { get; set; }

    /// <summary>This is the total amount of the line item, typically calculated as price multiplied by quantity, in minor units. The currency is based on the account setting. Note - Our system will not validate the accuracy of this value. The merchant's application must calculate this value correctly</summary>
    [JsonProperty("totalAmount")]
    public long? TotalAmount { get; set; }
}
