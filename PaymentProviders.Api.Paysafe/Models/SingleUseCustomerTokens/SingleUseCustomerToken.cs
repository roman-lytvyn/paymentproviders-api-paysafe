using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>SingleUseCustomerToken</summary>
public class SingleUseCustomerToken
{
    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This specifies the payment type for which you are creating the single-use token.</summary>
    [JsonProperty("paymentType")]
    public List<string>? PaymentType { get; set; }

    /// <summary>This is the ID returned in the response. This ID can be used for future associated requests, e.g., to look up the Payment Handle.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is the period of time, in seconds, the singleUseCustomerToken is valid before expiration.</summary>
    [JsonProperty("timeToLiveSeconds")]
    public long? TimeToLiveSeconds { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This token can be used in the Payments Checkout to populate the checkout with customer information.</summary>
    [JsonProperty("singleUseCustomerToken")]
    public string? SingleUseCustomerTokenValue { get; set; }

    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>This is the customer's first name</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>This is the customer's middle name</summary>
    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    /// <summary>This is the customer's last name</summary>
    [JsonProperty("lastname")]
    public string? Lastname { get; set; }

    /// <summary>Customer's date of birth information</summary>
    [JsonProperty("dateOfBirth")]
    public DateOfBirth? DateOfBirth { get; set; }

    /// <summary>This is the customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>This is the customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>This is the customer's IP address</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>This is the customer's nationality</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>This is an array of addresses associated with the customer</summary>
    [JsonProperty("addresses")]
    public List<Address>? Addresses { get; set; }

    /// <summary>This is an array of payment handles associated with the customer</summary>
    [JsonProperty("paymentHandles")]
    public List<CustomerPaymentHandle>? PaymentHandles { get; set; }

    /// <summary>This is the ID of the customer profile used for this request.</summary>
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }
}
