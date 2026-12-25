using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Payload required for creating a new customer for a merchant in Paysafe environment.</summary>
public class CustomerRequest
{
    /// <summary>This is a customer ID that the merchant provides with the request for their own internal customer identification. This value must be unique for each customer belonging to a merchant.</summary>
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>This is the customer's first name</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>This is the customer's middle name</summary>
    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    /// <summary>This is the customer's last name</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>Customer's date of birth information</summary>
    [JsonProperty("dateOfBirth")]
    public DateOfBirth? DateOfBirth { get; set; }

    /// <summary>This is the customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>This is the customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>This is the customer's cell phone number</summary>
    [JsonProperty("cellPhone")]
    public string? CellPhone { get; set; }

    /// <summary>This is the customer's nationality</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>This is the customer's IP address</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>This is the paymentHandleToken that is present in the response to a single-use Payment Handle creation request. Note: It is a mandatory field only if we are trying to *Create a Customer Using a Single-Use Payment Handle Token*.</summary>
    [JsonProperty("paymentHandleTokenFrom")]
    public string? PaymentHandleTokenFrom { get; set; }

    /// <summary>Account Id in the Paysafe system</summary>
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}
