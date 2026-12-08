using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe;

/// <summary>The error Paysafe returned.</summary>
public class PaysafeError
{
	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("details")]
	public List<string>? Details { get; set; }

	[JsonProperty("fieldErrors")]
	public List<PaysafeFieldError>? FieldErrors { get; set; }

	/// <summary>HTTP status of the answer.</summary>
	public int? Status { get; set; }

	/// <summary>Text of the answer when it is not a Paysafe error.</summary>
	public string? Detail { get; set; }

	public override string ToString()
	{
		if (Code == null && Message == null)
			return Detail ?? Status?.ToString() ?? "";

		var text = $"{Code} {Message}".Trim();
		if (FieldErrors != null && FieldErrors.Count > 0)
			text += " (" + string.Join("; ", FieldErrors.Select(field => field.ToString())) + ")";
		return text;
	}
}

/// <summary>A request field that was rejected.</summary>
public class PaysafeFieldError
{
	[JsonProperty("field")]
	public string? Field { get; set; }

	[JsonProperty("error")]
	public string? Error { get; set; }

	public override string ToString() => $"{Field}: {Error}";
}
