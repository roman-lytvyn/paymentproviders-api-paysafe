namespace PaymentProviders.Api.Paysafe;

/// <summary>Connection settings of a <see cref="PaysafeApiClient"/>.</summary>
public class PaysafeApiSettings
{
	/// <summary>Private API key in the form <c>username:password</c>, from the Business Portal; sent with HTTP Basic authentication.</summary>
	public string ApiKey { get; set; } = "";

	/// <summary>One of <see cref="PaysafeEnvironment"/>. Chooses the address when <see cref="BaseUrl"/> is not set.</summary>
	public string Environment { get; set; } = PaysafeEnvironment.Test;

	/// <summary>Address of the platform, without the <c>/paymenthub</c> path. Set it to reach another environment.</summary>
	public string? BaseUrl { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }

	internal string ResolveBaseUrl() =>
		BaseUrl ?? (Environment == PaysafeEnvironment.Live ? "https://api.paysafe.com" : "https://api.test.paysafe.com");
}
