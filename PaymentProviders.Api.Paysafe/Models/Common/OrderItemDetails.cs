using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Order details for 3DS authentication</summary>
public class OrderItemDetails
{
    /// <summary>For a pre-ordered purchase, this is the date that the merchandise is expected to be available</summary>
    [JsonProperty("preOrderItemAvailabilityDate")]
    public string? PreOrderItemAvailabilityDate { get; set; }

    [JsonProperty("preOrderPurchaseIndicator")]
    public string? PreOrderPurchaseIndicator { get; set; }

    [JsonProperty("reorderItemsIndicator")]
    public string? ReorderItemsIndicator { get; set; }

    [JsonProperty("shippingIndicator")]
    public string? ShippingIndicator { get; set; }
}
