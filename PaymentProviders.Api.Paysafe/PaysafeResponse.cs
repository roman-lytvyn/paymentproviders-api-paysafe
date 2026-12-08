using System.Net;

namespace PaymentProviders.Api.Paysafe;

/// <summary>The outcome of one Paysafe call. API errors are returned here, not thrown.</summary>
public partial class PaysafeResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Paysafe returned, when the call failed.</summary>
	public PaysafeError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
