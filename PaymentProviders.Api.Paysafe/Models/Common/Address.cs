using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are the address details associated with the customer</summary>
public class Address
{
    /// <summary>This is the ID of request, returned in the response.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This is an alias defined by the customer for this address (e.g., \"home address\").</summary>
    [JsonProperty("nickName")]
    public string? NickName { get; set; }

    /// <summary>This is the first line of the customer's street address. Note: This is required only when the address is to be used in association with a bank account.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>This is the second line of the customer's street address, if required.</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    /// <summary>This is the city where the address is located. Note: This is required only when the address is to be used in association with a bank account.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>This is the state/province/region in which the customer lives. See Province Codes or State Codes for Canada or the United States. Other countries have no restrictions.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>This is the country where the address is located. See Country codes</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>This is the zip, postal, or post code of the customer's address.</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>This is the customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Flag to mark this address as the default shipping address</summary>
    [JsonProperty("defaultShippingAddressIndicator")]
    public bool? DefaultShippingAddressIndicator { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}
