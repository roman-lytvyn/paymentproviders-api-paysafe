namespace PaymentProviders.Api.Paysafe;

/// <summary>The outcome of a Paysafe call that answers with a body.</summary>
public class PaysafeResponse<T> : PaysafeResponse
{
	/// <summary>The parsed body of a successful call; empty when Paysafe answered without one.</summary>
	public T? Value { get; set; }
}
