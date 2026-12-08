using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details about the customer's browser.</summary>
public class BrowserDetails
{
    /// <summary>This is the exact content of the HTTP accept header as sent to the 3DS Requestor from the cardholder’s browser.</summary>
    [JsonProperty("acceptHeader")]
    public string? AcceptHeader { get; set; }

    [JsonProperty("colorDepthBits")]
    public string? ColorDepthBits { get; set; }

    /// <summary>Indicates if Java is enabled in the browser</summary>
    [JsonProperty("javaEnabled")]
    public bool? JavaEnabled { get; set; }

    /// <summary>Indicates if JavaScript is enabled in the browser</summary>
    [JsonProperty("javaScriptEnabled")]
    public bool? JavaScriptEnabled { get; set; }

    /// <summary>The browser language</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>The screen height in pixels</summary>
    [JsonProperty("screenHeight")]
    public long? ScreenHeight { get; set; }

    /// <summary>The screen width in pixels</summary>
    [JsonProperty("screenWidth")]
    public long? ScreenWidth { get; set; }

    /// <summary>This is the date and time the request was processed. The ISO 8601 date format is expected, i.e., YYYY-MM-DD-THH:MM:SSZ.</summary>
    [JsonProperty("timeZoneOffset")]
    public long? TimeZoneOffset { get; set; }

    /// <summary>The browser user agent string</summary>
    [JsonProperty("userAgent")]
    public string? UserAgent { get; set; }
}
