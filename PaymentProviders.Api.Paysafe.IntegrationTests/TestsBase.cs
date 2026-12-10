namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Paysafe test platform, so nothing is charged. They are skipped
/// (not failed) when no key is configured, see <see cref="PaysafeTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static PaysafeApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static PaysafeApiClient Api
	{
		get
		{
			if (!PaysafeTestConfig.IsComplete)
				Assert.Ignore("Set PAYSAFE_API_KEY (or PAYSAFE_KEY_FILE) to the private API key (username:password) of the Paysafe test platform to run the integration tests.");

			return _client ??= new PaysafeApiClient(new PaysafeApiSettings
			{
				ApiKey = PaysafeTestConfig.ApiKey!,
				Environment = PaysafeEnvironment.Test,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Paysafe accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(PaysafeResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Paysafe accepted the call.</summary>
	protected static void Ok(PaysafeResponse response) =>
		Assert.That(response.IsSuccess, Is.True, Describe(response));

	/// <summary>Fails the test unless Paysafe refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(PaysafeResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(PaysafeResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Creates a customer and returns it.</summary>
	protected static async Task<Customer> CreateCustomerAsync() =>
		Ok(await Api.Customers.CreateAsync(new CustomerRequest
		{
			MerchantCustomerId = Unique("customer"),
			Locale = "en_US",
			FirstName = "Jane",
			LastName = "Doe",
			Email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com"
		}));
}
