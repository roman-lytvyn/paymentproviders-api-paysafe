using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Merchant details for the transaction.</summary>
public class MerchantDescriptor
{
    /// <summary>This is a merchant descriptor that will be displayed on a customer’s card statement.</summary>
    [JsonProperty("dynamicDescriptor")]
    public string? DynamicDescriptor { get; set; }

    /// <summary>This is the merchant's phone number, which is appended to the merchant descriptor on a customer's card statement. Note: This field is used only in case of payment.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
