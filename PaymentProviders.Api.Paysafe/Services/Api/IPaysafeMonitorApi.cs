using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeMonitorApi
{
    [Get("/v1/monitor")]
    Task<ApiResponse<MonitorResponse>> Get([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
