using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Paysafe.Webhooks;

/// <summary>A notification Paysafe sent. Its <see cref="EventName"/> is one of <see cref="PaysafeWebhookEventNames"/>.</summary>
[JsonConverter(typeof(PaysafeWebhookEventConverter))]
public class PaysafeWebhookEvent
{
	[JsonProperty("eventName")]
	public string? EventName { get; set; }

	[JsonProperty("eventDate")]
	public string? EventDate { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("resourceId")]
	public string? ResourceId { get; set; }

	[JsonProperty("attemptNumber")]
	public int? AttemptNumber { get; set; }

	/// <summary>The resource the event is about, as sent.</summary>
	[JsonProperty("payload")]
	public JObject? Payload { get; set; }
}
