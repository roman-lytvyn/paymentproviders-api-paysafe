using System.Net;

namespace PaymentProviders.Api.Paysafe.Transport;

internal sealed partial class PaysafeTransport
{
	public IDictionary<string, string> Headers(PaysafeRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.Simulator != null)
			headers["Simulator"] = requestOptions.Simulator;
		return headers;
	}

	private static PaysafeError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		var inner = json?["error"] as Newtonsoft.Json.Linq.JObject;
		if (inner == null)
			return new PaysafeError { Status = (int)status, Detail = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };

		var error = inner.ToObject<PaysafeError>(Newtonsoft.Json.JsonSerializer.Create(JsonSettings)) ?? new PaysafeError();
		error.Status = (int)status;
		return error;
	}

	private static PaysafeError Unreadable(string message) => new() { Detail = message };
}
