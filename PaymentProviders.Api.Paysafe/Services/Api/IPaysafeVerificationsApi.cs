using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeVerificationsApi
{
    [Get("/v1/verifications")]
    Task<ApiResponse<VerificationList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/verifications")]
    Task<ApiResponse<Verification>> Create([Body] VerificationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/verifications/{verificationId}")]
    Task<ApiResponse<Verification>> Get(string verificationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
