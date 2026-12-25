namespace PaymentProviders.Api.Paysafe.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventNameOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryNames().Where(name => !covered.Contains(name)), Is.Empty);
	}

	[Test]
	public void NoEventNameIsBothDeliveredAndLimited()
	{
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}
}
