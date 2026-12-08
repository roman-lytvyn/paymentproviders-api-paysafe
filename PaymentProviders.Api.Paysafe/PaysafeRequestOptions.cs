namespace PaymentProviders.Api.Paysafe;

/// <summary>Headers of a single call.</summary>
public class PaysafeRequestOptions
{
	/// <summary>Sent as <c>Simulator</c> on the test platform to force an outcome, for example <c>EXTERNAL</c> or <c>INTERNAL</c>.</summary>
	public string? Simulator { get; set; }
}
