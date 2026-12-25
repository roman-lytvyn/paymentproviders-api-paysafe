using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Customer profile information - required for fundingTransaction in CARD payments, VIP Preferred, Play+ Registration, and paysafecard Payout</summary>
public class Profile
{
    /// <summary>The customer's profile ID in the system. If this is present, other fields are not required</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of customer in the system, returned in the response</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Reference number for the customer created by the merchant. Must be unique for each customer</summary>
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The customer's first name</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>The customer's last name</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    /// <summary>The customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The customer's phone number</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("emailVerified")]
    public string? EmailVerified { get; set; }

    [JsonProperty("phoneVerified")]
    public string? PhoneVerified { get; set; }

    /// <summary>Customer's date of birth information</summary>
    [JsonProperty("dateOfBirth")]
    public DateOfBirth? DateOfBirth { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>The customer's nationality</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>Customer's identity documents</summary>
    [JsonProperty("identityDocuments")]
    public List<IdentityDocument>? IdentityDocuments { get; set; }

    [JsonProperty("kycStatus")]
    public string? KycStatus { get; set; }
}
