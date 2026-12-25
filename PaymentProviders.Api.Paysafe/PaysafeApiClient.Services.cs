using PaymentProviders.Api.Paysafe.Services;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe;

public sealed partial class PaysafeApiClient
{
    public MonitorService Monitor { get; private set; } = null!;

    public PaymentMethodsService PaymentMethods { get; private set; } = null!;

    public PaymentHandlesService PaymentHandles { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public SettlementsService Settlements { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public VoidAuthorizationsService VoidAuthorizations { get; private set; } = null!;

    public VerificationsService Verifications { get; private set; } = null!;

    public OriginalCreditsService OriginalCredits { get; private set; } = null!;

    public StandaloneCreditsService StandaloneCredits { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public CustomerAddressesService CustomerAddresses { get; private set; } = null!;

    public CustomerPaymentHandlesService CustomerPaymentHandles { get; private set; } = null!;

    public SingleUseCustomerTokensService SingleUseCustomerTokens { get; private set; } = null!;

    public MandatesService Mandates { get; private set; } = null!;

    private void CreateServices(PaysafeTransport transport)
    {
        Monitor = new MonitorService(transport);
        PaymentMethods = new PaymentMethodsService(transport);
        PaymentHandles = new PaymentHandlesService(transport);
        Payments = new PaymentsService(transport);
        Settlements = new SettlementsService(transport);
        Refunds = new RefundsService(transport);
        VoidAuthorizations = new VoidAuthorizationsService(transport);
        Verifications = new VerificationsService(transport);
        OriginalCredits = new OriginalCreditsService(transport);
        StandaloneCredits = new StandaloneCreditsService(transport);
        Customers = new CustomersService(transport);
        CustomerAddresses = new CustomerAddressesService(transport);
        CustomerPaymentHandles = new CustomerPaymentHandlesService(transport);
        SingleUseCustomerTokens = new SingleUseCustomerTokensService(transport);
        Mandates = new MandatesService(transport);
    }
}
