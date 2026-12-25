using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeSingleUseCustomerTokensApi
{
    [Post("/v1/customers/{customerId}/singleusecustomertokens")]
    Task<ApiResponse<SingleUseCustomerToken>> Create(string customerId, [Body] SingleUseCustomerTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/singleusecustomertokens/{singleUseCustomerTokenId}")]
    Task<ApiResponse<SingleUseCustomerToken>> Get(string singleUseCustomerTokenId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
