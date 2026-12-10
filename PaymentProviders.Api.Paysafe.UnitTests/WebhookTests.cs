using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Paysafe.Webhooks;

namespace PaymentProviders.Api.Paysafe.UnitTests;

public class WebhookTests
{
	private const string Body = """{"eventName":"PAYMENT_HANDLE_PAYABLE","type":"PAYMENT_HANDLE","resourceId":"h-1","attemptNumber":1,"payload":{"id":"h-1","status":"PAYABLE"}}""";

	private static string Sign(string secret)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(Body)));
	}

	[Test]
	public void AcceptsASignedWebhookAndReadsIt()
	{
		Assert.That(new PaysafeWebhookVerifier("secret-1").Verify(Sign("secret-1"), Body), Is.True);

		var webhook = PaysafeWebhookVerifier.Parse(Body);
		Assert.That(webhook.EventName, Is.EqualTo("PAYMENT_HANDLE_PAYABLE"));
		Assert.That(webhook.ResourceId, Is.EqualTo("h-1"));
		Assert.That((string?)webhook.Payload!["status"], Is.EqualTo("PAYABLE"));
	}

	[Test]
	public void RejectsAWrongSecretATamperedBodyAndAMissingSignature()
	{
		var verifier = new PaysafeWebhookVerifier("secret-1");
		Assert.That(verifier.Verify(Sign("other"), Body), Is.False);
		Assert.That(verifier.Verify(Sign("secret-1"), Body + " "), Is.False);
		Assert.That(verifier.Verify(null, Body), Is.False);
	}

	[Test]
	public void RefusesAnEmptySecret()
	{
		Assert.Throws<ArgumentException>(() => new PaysafeWebhookVerifier(" "));
	}

	[Test]
	public void ReadsEveryFieldOfTheEventAndKeepsTheTimestampAsText()
	{
		var webhook = PaysafeWebhookVerifier.Parse("""{"eventName":"PAYMENT_COMPLETED","eventDate":"2026-12-10T08:00:00Z","type":"PAYMENT","resourceId":"p-1","attemptNumber":2,"payload":{"id":"p-1"}}""");

		Assert.That(webhook.EventName, Is.EqualTo(PaysafeWebhookEventNames.PaymentCompleted));
		Assert.That(webhook.EventDate, Is.EqualTo("2026-12-10T08:00:00Z"));
		Assert.That(webhook.Type, Is.EqualTo("PAYMENT"));
		Assert.That(webhook.AttemptNumber, Is.EqualTo(2));
		Assert.That((string?)webhook.Payload!["id"], Is.EqualTo("p-1"));
	}

	[Test]
	public void ReadsAnEventWithoutPayload()
	{
		var webhook = PaysafeWebhookVerifier.Parse("""{"eventName":"PAYMENT_FAILED"}""");

		Assert.That(webhook.EventName, Is.EqualTo(PaysafeWebhookEventNames.PaymentFailed));
		Assert.That(webhook.Payload, Is.Null);
		Assert.That(webhook.AttemptNumber, Is.Null);
	}

	[Test]
	public void RefusesABodyThatIsNotAnEvent()
	{
		Assert.Throws<ArgumentException>(() => PaysafeWebhookVerifier.Parse("null"));
	}
}
