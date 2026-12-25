namespace PaymentProviders.Api.Paysafe;

/// <summary>Where the client sends its calls.</summary>
public static class PaysafeEnvironment
{
	/// <summary>Test platform; payments made there are not real.</summary>
	public const string Test = "test";

	/// <summary>Live platform.</summary>
	public const string Live = "live";
}
