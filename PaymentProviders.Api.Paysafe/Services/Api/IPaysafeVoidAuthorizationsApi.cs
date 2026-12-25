using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeVoidAuthorizationsApi
{
    [Post("/v1/payments/{paymentId}/voidauths")]
    Task<ApiResponse<VoidAuthorization>> Create(string paymentId, [Body] VoidAuthorizationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/voidauths/{voidAuthId}")]
    Task<ApiResponse<VoidAuthorization>> Get(string voidAuthId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/voidauths")]
    Task<ApiResponse<VoidAuthorizationsList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
