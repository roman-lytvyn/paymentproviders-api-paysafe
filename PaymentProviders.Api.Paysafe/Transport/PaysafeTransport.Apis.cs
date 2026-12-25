using System;
using System.Net.Http;
using PaymentProviders.Api.Paysafe.Services.Api;
using Refit;

namespace PaymentProviders.Api.Paysafe.Transport;

internal sealed partial class PaysafeTransport
{
    internal IPaysafeMonitorApi MonitorApi { get; private set; } = null!;
    internal IPaysafePaymentMethodsApi PaymentMethodsApi { get; private set; } = null!;
    internal IPaysafePaymentHandlesApi PaymentHandlesApi { get; private set; } = null!;
    internal IPaysafePaymentsApi PaymentsApi { get; private set; } = null!;
    internal IPaysafeSettlementsApi SettlementsApi { get; private set; } = null!;
    internal IPaysafeRefundsApi RefundsApi { get; private set; } = null!;
    internal IPaysafeVoidAuthorizationsApi VoidAuthorizationsApi { get; private set; } = null!;
    internal IPaysafeVerificationsApi VerificationsApi { get; private set; } = null!;
    internal IPaysafeOriginalCreditsApi OriginalCreditsApi { get; private set; } = null!;
    internal IPaysafeStandaloneCreditsApi StandaloneCreditsApi { get; private set; } = null!;
    internal IPaysafeCustomersApi CustomersApi { get; private set; } = null!;
    internal IPaysafeCustomerAddressesApi CustomerAddressesApi { get; private set; } = null!;
    internal IPaysafeCustomerPaymentHandlesApi CustomerPaymentHandlesApi { get; private set; } = null!;
    internal IPaysafeSingleUseCustomerTokensApi SingleUseCustomerTokensApi { get; private set; } = null!;
    internal IPaysafeMandatesApi MandatesApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        MonitorApi = RestService.For<IPaysafeMonitorApi>(client("default"), refitSettings);
        PaymentMethodsApi = RestService.For<IPaysafePaymentMethodsApi>(client("default"), refitSettings);
        PaymentHandlesApi = RestService.For<IPaysafePaymentHandlesApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<IPaysafePaymentsApi>(client("default"), refitSettings);
        SettlementsApi = RestService.For<IPaysafeSettlementsApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IPaysafeRefundsApi>(client("default"), refitSettings);
        VoidAuthorizationsApi = RestService.For<IPaysafeVoidAuthorizationsApi>(client("default"), refitSettings);
        VerificationsApi = RestService.For<IPaysafeVerificationsApi>(client("default"), refitSettings);
        OriginalCreditsApi = RestService.For<IPaysafeOriginalCreditsApi>(client("default"), refitSettings);
        StandaloneCreditsApi = RestService.For<IPaysafeStandaloneCreditsApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<IPaysafeCustomersApi>(client("default"), refitSettings);
        CustomerAddressesApi = RestService.For<IPaysafeCustomerAddressesApi>(client("default"), refitSettings);
        CustomerPaymentHandlesApi = RestService.For<IPaysafeCustomerPaymentHandlesApi>(client("default"), refitSettings);
        SingleUseCustomerTokensApi = RestService.For<IPaysafeSingleUseCustomerTokensApi>(client("default"), refitSettings);
        MandatesApi = RestService.For<IPaysafeMandatesApi>(client("default"), refitSettings);
    }
}
