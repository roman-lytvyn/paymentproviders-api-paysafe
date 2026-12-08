using System.Net.Http.Headers;
using System.Text;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe;

/// <summary>
/// Entry point of the Paysafe Payments API. Each resource is a property with its operations; every call returns a
/// <see cref="PaysafeResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class PaysafeApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public PaysafeApiClient(PaysafeApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ApiKey))
			throw new ArgumentException("The API key is required.", nameof(settings));

		var handler = innerHandler ?? new HttpClientHandler();
		if (logger != null)
			handler = new HttpLoggingHandler(logger, handler);

		var client = new HttpClient(handler, false) { BaseAddress = new Uri(settings.ResolveBaseUrl().TrimEnd('/') + "/paymenthub") };
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.ApiKey)));
		client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("PaymentProviders.Api.Paysafe", typeof(PaysafeApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			client.Timeout = settings.Timeout.Value;

		CreateServices(new PaysafeTransport(settings, _ => client));
	}

	/// <summary>Creates a client for the test platform, or for the live one when asked.</summary>
	/// <param name="apiKey">Private API key in the form <c>username:password</c>.</param>
	/// <param name="environment">One of <see cref="PaysafeEnvironment"/>; the test platform when omitted.</param>
	public static PaysafeApiClient Create(string apiKey, string environment = PaysafeEnvironment.Test) =>
		new(new PaysafeApiSettings { ApiKey = apiKey, Environment = environment });
}
