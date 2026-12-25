using System.Text.Json;

namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>
/// Settings of the Paysafe test account the integration tests run against. Each value comes from an environment variable,
/// with a JSON key file as the fallback. The file is named by <c>PAYSAFE_KEY_FILE</c> and holds the members named in brackets:
/// <list type="bullet">
/// <item><c>PAYSAFE_API_KEY</c> [<c>apiKey</c>] - the private API key of the test platform, in the form <c>username:password</c>.</item>
/// <item><c>PAYSAFE_ACCOUNT_ID</c> [<c>accountId</c>] - optional: the id of a card account of the test platform, needed by the webhook delivery tests.</item>
/// <item><c>PAYSAFE_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - optional: the inbox channel the webhook of the account points to.</item>
/// <item><c>PAYSAFE_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - optional: the secret of that webhook.</item>
/// </list>
/// </summary>
public static class PaysafeTestConfig
{
	public static string? ApiKey => Read("PAYSAFE_API_KEY", "apiKey");

	public static string? AccountId => Read("PAYSAFE_ACCOUNT_ID", "accountId");

	public static string? WebhookChannel => Read("PAYSAFE_WEBHOOK_CHANNEL", "webhookChannel");

	public static string? WebhookSecret => Read("PAYSAFE_WEBHOOK_SECRET", "webhookSecret");

	public static bool IsComplete => ApiKey != null && ApiKey.Contains(':');

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("PAYSAFE_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
