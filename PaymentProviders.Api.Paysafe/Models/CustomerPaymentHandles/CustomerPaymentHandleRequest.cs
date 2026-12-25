using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payload required for creating Payment Handle for a customer.</summary>
public class CustomerPaymentHandleRequest
{
    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This is the customer's IP address</summary>
    [JsonProperty("customerIp")]
    public string? CustomerIp { get; set; }

    /// <summary>Customer's billing details. You must send billingDetails if AVS (Address verification) is enabled. In 3DS flow, it is recommended to send billingDetails to improve acceptance rate.</summary>
    [JsonProperty("billingDetails")]
    public BillingDetails? BillingDetails { get; set; }

    /// <summary>This is the ID returned in the response to the address creation request.</summary>
    [JsonProperty("billingDetailsId")]
    public string? BillingDetailsId { get; set; }

    /// <summary>Card details to be used for the transaction</summary>
    [JsonProperty("card")]
    public UpdateCustomerRequestCard? Card { get; set; }

    /// <summary>This is the amount of the request, in minor units. For example, to process US $10.99, this value should be 1099. Note: The amount specified in the Payment request must match the amount specified in the Payment Handle request from which the paymentHandleToken is taken.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>This is an existing Customer Payment Handle, from which the payment instrument and profile details are retrieved. If this parameter is included you can omit the billingDetails object.</summary>
    [JsonProperty("paymentHandleTokenFrom")]
    public string? PaymentHandleTokenFrom { get; set; }

    /// <summary>Details of the EFT account to be used for the transaction.</summary>
    [JsonProperty("eft")]
    public Eft? Eft { get; set; }

    /// <summary>Duplicate check flag</summary>
    [JsonProperty("dupCheck")]
    public bool? DupCheck { get; set; }

    /// <summary>Details of the ach account to be used for the transaction.</summary>
    [JsonProperty("ach")]
    public Ach? Ach { get; set; }

    /// <summary>Details of the bacs account to be used for the transaction.</summary>
    [JsonProperty("bacs")]
    public Bacs? Bacs { get; set; }

    [JsonProperty("mandates")]
    public List<Mandate>? Mandates { get; set; }

    /// <summary>These are the details of the sepa account used for the transaction.</summary>
    [JsonProperty("sepa")]
    public Sepa? Sepa { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}
