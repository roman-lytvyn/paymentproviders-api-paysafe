namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>Endpoints no test can call successfully on the Paysafe test platform, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs a payment token that the payer's browser produces with Paysafe.js, or an account and a payment method that Paysafe enables per merchant account.",
			"POST /v1/paymenthandles", "GET /v1/paymenthandles/{paymentHandleId}",
			"POST /v1/customers/{customerId}/paymenthandles", "GET /v1/customers/{customerId}/paymenthandles/{paymentHandleId}",
			"PUT /v1/customers/{customerId}/paymenthandles/{paymentHandleId}", "DELETE /v1/customers/{customerId}/paymenthandles/{paymentHandleId}",
			"POST /v1/verifications", "GET /v1/verifications/{verificationId}",
			"POST /v1/originalcredits", "GET /v1/originalcredits/{originalCreditId}", "PUT /v1/originalcredits/{originalCreditId}",
			"POST /v1/standalonecredits", "GET /v1/standalonecredits/{standaloneCreditId}",
			"PUT /v1/standalonecredits/{standaloneCreditId}", "PATCH /v1/standalonecredits/{standaloneCreditId}");

		Add(reasons, "Needs a payment handle that a payer has authorised, which needs a browser to complete.",
			"POST /v1/payments", "GET /v1/payments/{paymentId}", "PUT /v1/payments/{paymentId}");

		Add(reasons, "Belongs to a payment that was authorised and completed, which a test cannot create.",
			"POST /v1/payments/{paymentId}/settlements", "GET /v1/settlements/{settlementId}", "PUT /v1/settlements/{settlementId}",
			"POST /v1/settlements/{settlementId}/refunds", "GET /v1/refunds/{refundId}", "PUT /v1/refunds/{refundId}",
			"POST /v1/payments/{paymentId}/voidauths", "GET /v1/voidauths/{voidAuthId}");

		Add(reasons, "Belongs to a payment handle of a customer, which a test cannot create.",
			"POST /v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates",
			"GET /v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates/{mandateId}",
			"PUT /v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates/{mandateId}");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
