namespace PaymentProviders.Api.Paysafe.Webhooks;

/// <summary>The event names Paysafe documents for webhooks, the values of <see cref="PaysafeWebhookEvent.EventName"/>.</summary>
public static class PaysafeWebhookEventNames
{
	/// <summary>A payment handle was created.</summary>
	public const string PaymentHandleInitiated = "PAYMENT_HANDLE_INITIATED";

	/// <summary>A payment handle can be used to pay.</summary>
	public const string PaymentHandlePayable = "PAYMENT_HANDLE_PAYABLE";

	/// <summary>A payment handle is being processed.</summary>
	public const string PaymentHandleProcessing = "PAYMENT_HANDLE_PROCESSING";

	/// <summary>A payment handle was completed.</summary>
	public const string PaymentHandleCompleted = "PAYMENT_HANDLE_COMPLETED";

	/// <summary>A payment handle failed.</summary>
	public const string PaymentHandleFailed = "PAYMENT_HANDLE_FAILED";

	/// <summary>A payment handle expired.</summary>
	public const string PaymentHandleExpired = "PAYMENT_HANDLE_EXPIRED";

	/// <summary>A payment was completed.</summary>
	public const string PaymentCompleted = "PAYMENT_COMPLETED";

	/// <summary>A payment is pending.</summary>
	public const string PaymentPending = "PAYMENT_PENDING";

	/// <summary>A payment is held for a review.</summary>
	public const string PaymentHeld = "PAYMENT_HELD";

	/// <summary>A payment failed.</summary>
	public const string PaymentFailed = "PAYMENT_FAILED";

	/// <summary>A payment was cancelled.</summary>
	public const string PaymentCancelled = "PAYMENT_CANCELLED";

	/// <summary>A settlement was completed.</summary>
	public const string SettlementCompleted = "SETTLEMENT_COMPLETED";

	/// <summary>A settlement is pending.</summary>
	public const string SettlementPending = "SETTLEMENT_PENDING";

	/// <summary>A settlement failed.</summary>
	public const string SettlementFailed = "SETTLEMENT_FAILED";

	/// <summary>A settlement was cancelled.</summary>
	public const string SettlementCancelled = "SETTLEMENT_CANCELLED";

	/// <summary>A refund was completed.</summary>
	public const string RefundCompleted = "REFUND_COMPLETED";

	/// <summary>A refund is pending.</summary>
	public const string RefundPending = "REFUND_PENDING";

	/// <summary>A refund failed.</summary>
	public const string RefundFailed = "REFUND_FAILED";

	/// <summary>A refund was cancelled.</summary>
	public const string RefundCancelled = "REFUND_CANCELLED";

	/// <summary>A void of an authorization was completed.</summary>
	public const string VoidAuthorizationCompleted = "VOID_AUTHORIZATION_COMPLETED";

	/// <summary>A void of an authorization failed.</summary>
	public const string VoidAuthorizationFailed = "VOID_AUTHORIZATION_FAILED";

	/// <summary>A verification was completed.</summary>
	public const string VerificationCompleted = "VERIFICATION_COMPLETED";

	/// <summary>A verification failed.</summary>
	public const string VerificationFailed = "VERIFICATION_FAILED";

	/// <summary>An original credit was completed.</summary>
	public const string OriginalCreditCompleted = "ORIGINAL_CREDIT_COMPLETED";

	/// <summary>An original credit is pending.</summary>
	public const string OriginalCreditPending = "ORIGINAL_CREDIT_PENDING";

	/// <summary>An original credit failed.</summary>
	public const string OriginalCreditFailed = "ORIGINAL_CREDIT_FAILED";

	/// <summary>A standalone credit was completed.</summary>
	public const string StandaloneCreditCompleted = "STANDALONE_CREDIT_COMPLETED";

	/// <summary>A standalone credit is pending.</summary>
	public const string StandaloneCreditPending = "STANDALONE_CREDIT_PENDING";

	/// <summary>A standalone credit failed.</summary>
	public const string StandaloneCreditFailed = "STANDALONE_CREDIT_FAILED";
}
