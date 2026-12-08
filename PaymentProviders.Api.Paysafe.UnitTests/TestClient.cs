using System.Text;

namespace PaymentProviders.Api.Paysafe.UnitTests;

public static class TestClient
{
	public const string ApiKey = "user-1:secret-1";

	public static PaysafeApiClient Client(this StubHandler stub) =>
		new(new PaysafeApiSettings { ApiKey = ApiKey }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.Scheme, Is.EqualTo("Basic"));
		Assert.That(request.Headers.Authorization.Parameter, Is.EqualTo(Convert.ToBase64String(Encoding.UTF8.GetBytes(ApiKey))));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api.test.paysafe.com"));
		Assert.That(request.RequestUri.AbsolutePath, Does.StartWith("/paymenthub/"));
	}
}
