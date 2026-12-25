using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Paysafe.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="PaysafeWebhookEvent"/>.</summary>
internal sealed class PaysafeWebhookEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(PaysafeWebhookEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		// Timestamps stay as the text Paysafe wrote.
		reader.DateParseHandling = DateParseHandling.None;
		var json = JObject.Load(reader);
		return new PaysafeWebhookEvent
		{
			EventName = Text(json["eventName"]),
			EventDate = Text(json["eventDate"]),
			Type = Text(json["type"]),
			ResourceId = Text(json["resourceId"]),
			AttemptNumber = json["attemptNumber"] is { Type: JTokenType.Integer } attempt ? (int?)attempt : null,
			Payload = json["payload"] as JObject
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	private static string? Text(JToken? token) => token == null || token.Type == JTokenType.Null ? null : (string?)token;
}
