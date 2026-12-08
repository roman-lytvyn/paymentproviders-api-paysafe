using System.Net;

namespace PaymentProviders.Api.Paysafe.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheKeyWithBasicAuthentication()
	{
		var stub = new StubHandler();
		await stub.Client().Customers.GetAsync("cust-1");

		TestClient.AssertSignedIn(stub.Requests.Single());
		Assert.That(stub.Requests.Single().RequestUri!.AbsolutePath, Is.EqualTo("/paymenthub/v1/customers/cust-1"));
	}

	[Test]
	public async Task SendsTheSimulatorHeader()
	{
		var stub = new StubHandler();
		await stub.Client().Customers.GetAsync("cust-1", requestOptions: new PaysafeRequestOptions { Simulator = "EXTERNAL" });

		Assert.That(stub.Requests.Single().Headers.GetValues("Simulator").Single(), Is.EqualTo("EXTERNAL"));
	}

	[Test]
	public async Task ReadsTheErrorOfAFailedCall()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"""{"error":{"code":"5068","message":"Invalid fields","fieldErrors":[{"field":"email","error":"must be valid"}]}}"""));
		var response = await stub.Client().Customers.GetAsync("cust-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo("5068"));
		Assert.That(response.Error.FieldErrors!.Single().Field, Is.EqualTo("email"));
		Assert.That(response.Error.Status, Is.EqualTo(400));
	}

	[Test]
	public async Task KeepsTheTextOfAnAnswerThatIsNotAnError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "bad gateway"));
		var response = await stub.Client().Customers.GetAsync("cust-1");

		Assert.That(response.Error!.Detail, Is.EqualTo("bad gateway"));
	}

	[Test]
	public void RefusesAMissingKey()
	{
		Assert.Throws<ArgumentException>(() => new PaysafeApiClient(new PaysafeApiSettings()));
	}

	[Test]
	public void UsesTheLivePlatformWhenAsked()
	{
		Assert.That(new PaysafeApiSettings { Environment = PaysafeEnvironment.Live }.ResolveBaseUrl(), Is.EqualTo("https://api.paysafe.com"));
	}
}
