using PaymentProviders.Api.Paysafe.Webhooks;

namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>
/// Real webhooks Paysafe sends for the payment handles the tests create. The webhook address is set in the Business
/// Portal, so it has to be <c>{WEBHOOK_INBOX_URL}/{PAYSAFE_WEBHOOK_CHANNEL}</c>; see <see cref="WebhookInbox"/>. Skipped when
/// the inbox, the channel, the shared secret or the account id is missing. Every delivery is checked against its
/// signature as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Listen()
	{
		if (!WebhookInbox.IsConfigured || PaysafeTestConfig.WebhookChannel == null || PaysafeTestConfig.WebhookSecret == null || PaysafeTestConfig.AccountId == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN, PAYSAFE_WEBHOOK_CHANNEL (the channel the webhook of the account points to), PAYSAFE_WEBHOOK_SECRET and PAYSAFE_ACCOUNT_ID to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectToChannelAsync(PaysafeTestConfig.WebhookChannel!);
	}

	[TearDown]
	public async Task Stop()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CreatedPaymentHandle_SendsPaymentHandleInitiated()
	{
		var handle = Ok(await Api.PaymentHandles.CreateAsync(new PaymentHandleRequest
		{
			MerchantRefNum = Unique("handle"),
			TransactionType = "PAYMENT",
			AccountId = PaysafeTestConfig.AccountId,
			PaymentType = "CARD",
			Amount = 1000,
			CurrencyCode = "USD",
			CustomerIp = "203.0.113.10",
			Card = new Card
			{
				CardNum = "4111111111111111",
				CardExpiry = new CardExpiry { Month = 12, Year = DateTime.UtcNow.Year + 2 },
				Cvv = "123",
				HolderName = "Jane Doe"
			},
			BillingDetails = new BillingDetails { Street = "1 Main Street", City = "Springfield", State = "CA", Country = "US", Zip = "90001" },
			ReturnLinks = new List<ReturnLink>
			{
				new() { Rel = "default", Href = "https://example.com/return", Method = "GET" }
			}
		}));

		var delivery = await _inbox.WaitForAsync(candidate =>
		{
			var read = TryRead(candidate.Text);
			return read?.EventName == PaysafeWebhookEventNames.PaymentHandleInitiated && read.ResourceId == handle.Id;
		}, Delivery, $"{PaysafeWebhookEventNames.PaymentHandleInitiated} of payment handle {handle.Id}");

		var verifier = new PaysafeWebhookVerifier(PaysafeTestConfig.WebhookSecret!);
		Assert.That(verifier.Verify(delivery.Header("Signature"), delivery.Text), Is.True, "The signature of the delivery does not match.");
	}

	private static PaysafeWebhookEvent? TryRead(string body)
	{
		try
		{
			return PaysafeWebhookVerifier.Parse(body);
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}
