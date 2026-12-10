using System.Reflection;
using PaymentProviders.Api.Paysafe.Webhooks;

namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>
/// The event names of <see cref="PaysafeWebhookEventNames"/> no test can have delivered, each with the reason.
/// Creating a payment handle with a test card is an API call and is delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The event names the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { PaysafeWebhookEventNames.PaymentHandleInitiated };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var name in LibraryNames().Except(Delivered))
			reasons[name] = Reason(name);
		return reasons;
	}

	private static string Reason(string name)
	{
		if (name.StartsWith("PAYMENT_HANDLE_", StringComparison.Ordinal))
			return "Follows the authorisation of the payer, which no API call can complete.";
		if (name.StartsWith("PAYMENT_", StringComparison.Ordinal) || name.StartsWith("VOID_AUTHORIZATION_", StringComparison.Ordinal))
			return "Follows a payment handle that a payer authorised, which a test needs a browser to create.";
		if (name.StartsWith("SETTLEMENT_", StringComparison.Ordinal) || name.StartsWith("REFUND_", StringComparison.Ordinal))
			return "Follows a completed payment, which a test cannot create.";
		return "Follows an action no test of the account performs.";
	}

	/// <summary>Every event name constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryNames() =>
		typeof(PaysafeWebhookEventNames).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
