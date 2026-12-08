using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Billing address for Google Pay</summary>
public class GooglePayBillingAddress
{
    /// <summary>The address1 of the contact</summary>
    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    /// <summary>The address2 of the contact</summary>
    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    /// <summary>The address3 of the contact</summary>
    [JsonProperty("address3")]
    public string? Address3 { get; set; }

    /// <summary>The state for the contact</summary>
    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    /// <summary>The contact's two-letter ISO 3166 country code</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>The city for the contact</summary>
    [JsonProperty("locality")]
    public string? Locality { get; set; }

    /// <summary>The contact's name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The zip code or postal code, where applicable, for the contact</summary>
    [JsonProperty("postalCode")]
    public long? PostalCode { get; set; }

    /// <summary>Sorting code</summary>
    [JsonProperty("sortingCode")]
    public long? SortingCode { get; set; }
}
