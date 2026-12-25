using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>If you want to pass encrypted Apple Pay token then you must generate Payment Processing Certificate through Paysafe Optic Portal. If you want to pass decrypted Apple Pay token then you can skip Certificate generation through Paysafe Optic Portal. In case of encrypted token, include fields version, data, signature and header. In case of decrypted token, include field decryptedData.</summary>
public class ApplePayTokenPaymentData
{
    /// <summary>Version parameter of Apple Pay Token</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>Apple Pay data hash of customer card</summary>
    [JsonProperty("data")]
    public string? Data { get; set; }

    /// <summary>Apple pay signature data</summary>
    [JsonProperty("signature")]
    public string? Signature { get; set; }

    /// <summary>Header parameter of Apple Pay Token</summary>
    [JsonProperty("header")]
    public ApplePayTokenHeader? Header { get; set; }

    /// <summary>Details of ApplePay Payment token returned by Apple Pay JS</summary>
    [JsonProperty("decryptedData")]
    public ApplePayDecryptedData? DecryptedData { get; set; }
}
