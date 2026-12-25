using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafePaymentMethodsApi
{
    [Get("/v1/paymentmethods")]
    Task<ApiResponse<LookUpPaymentMethodsResponse>> Lookup([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
