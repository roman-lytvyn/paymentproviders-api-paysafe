using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Webhooks;

/// <summary>
/// Checks a webhook: the signature header holds the base64 HMAC-SHA256 of the request body made with the webhook secret.
/// </summary>
public class PaysafeWebhookVerifier
{
	private readonly byte[] _secret;

	/// <param name="secret">Webhook secret, as shown in the Business Portal.</param>
	public PaysafeWebhookVerifier(string secret)
	{
		// An empty secret would produce a signature anyone can compute.
		if (string.IsNullOrWhiteSpace(secret))
			throw new ArgumentException("A webhook secret is required.", nameof(secret));

		_secret = Encoding.UTF8.GetBytes(secret);
	}

	/// <summary>Checks a webhook.</summary>
	/// <param name="signature">Value of the signature header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrEmpty(body))
			return false;

		using var hmac = new HMACSHA256(_secret);
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(body!)));
		return FixedTimeEquals(expected, signature!.Trim());
	}

	/// <summary>Reads the event of a webhook.</summary>
	public static PaysafeWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<PaysafeWebhookEvent>(body, PaysafeTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
