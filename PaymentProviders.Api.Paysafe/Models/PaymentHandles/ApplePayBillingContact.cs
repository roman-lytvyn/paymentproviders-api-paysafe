using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The billing contact provided by the user for this transaction in Apple Pay wallet</summary>
public class ApplePayBillingContact
{
    /// <summary>The street portion of the address for the contact</summary>
    [JsonProperty("addressLines")]
    public List<string>? AddressLines { get; set; }

    /// <summary>The state for the contact</summary>
    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    /// <summary>The name of the country or region for the contact</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The contact's two-letter ISO 3166 country code</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>The contact's family name</summary>
    [JsonProperty("familyName")]
    public string? FamilyName { get; set; }

    /// <summary>The contact's given name</summary>
    [JsonProperty("givenName")]
    public string? GivenName { get; set; }

    /// <summary>The city for the contact</summary>
    [JsonProperty("locality")]
    public string? Locality { get; set; }

    /// <summary>The phonetic spelling of the contact's family name</summary>
    [JsonProperty("phoneticFamilyName")]
    public string? PhoneticFamilyName { get; set; }

    /// <summary>The phonetic spelling of the contact's given name</summary>
    [JsonProperty("phoneticGivenName")]
    public string? PhoneticGivenName { get; set; }

    /// <summary>The zip code or postal code, where applicable, for the contact</summary>
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>The subadministrative area (such as a county or other region) in a postal address</summary>
    [JsonProperty("subAdministrativeArea")]
    public string? SubAdministrativeArea { get; set; }

    /// <summary>Additional information associated with the location, typically defined at the city or town level (such as district or neighborhood), in a postal address</summary>
    [JsonProperty("subLocality")]
    public string? SubLocality { get; set; }
}
