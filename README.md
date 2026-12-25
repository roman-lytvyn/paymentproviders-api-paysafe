# Paysafe Payments API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fpaysafe?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paysafe/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fpaysafe%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/paysafe/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Paysafe)](https://www.nuget.org/packages/PaymentProviders.Api.Paysafe)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/paysafe/-/blob/main/LICENSE)

A typed client for the [Paysafe Payments API](https://developer.paysafe.com): payment handles, payments, settlements,
refunds, voids, verifications, credits, customers, mandates and webhooks.

- **Grouped by resource.** `client.PaymentHandles`, `client.Payments`, `client.Refunds`, `client.Customers`, each behind its own interface.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Paysafe's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Paysafe
```

## Quick start

1. Sign in to the [Paysafe Business Portal](https://developer.paysafe.com/en/) and open Developer > API Keys.
2. Copy the private API key. It is shown as `username:password`, and the client takes it as is.
3. Create the client:

```csharp
var paysafe = PaysafeApiClient.Create(apiKey);

var customer = await paysafe.Customers.GetAsync(customerId);

if (customer.IsSuccess)
    Console.WriteLine(customer.Value!.Status);
else
    Console.WriteLine(customer.Error);
```

The client uses the test platform by default. Pass `PaysafeEnvironment.Live` as the second argument for real payments.
On the test platform, `PaysafeRequestOptions.Simulator` forces an outcome.

## Common tasks

### Take a payment with a payment handle token

```csharp
var payment = await paysafe.Payments.CreateAsync(new PaymentRequest
{
    MerchantRefNum = $"order-{orderNumber}",
    Amount = 4200, // in the smallest unit: 42.00
    CurrencyCode = "USD",
    PaymentHandleToken = token, // from the Paysafe.js checkout
    SettleWithAuth = true
});
```

### Look a payment up

```csharp
var payment = await paysafe.Payments.GetAsync(paymentId);
```

### Refund a settlement

```csharp
var refund = await paysafe.Refunds.CreateAsync(settlementId, new RefundRequest
{
    MerchantRefNum = $"refund-{orderNumber}",
    Amount = 500
});
```

### Store a customer

```csharp
var customer = await paysafe.Customers.CreateAsync(new CustomerRequest
{
    MerchantCustomerId = "customer-1",
    FirstName = "Jane",
    LastName = "Doe"
});
```

## Handling responses

Calls return `PaysafeResponse<T>`, or `PaysafeResponse` when Paysafe sends nothing back.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Paysafe accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the result, `null` when the call failed |
| `Error` | what Paysafe reported (`Code`, `Message`, `FieldErrors`), `null` when the call succeeded |

```csharp
var response = await paysafe.Payments.GetAsync(paymentId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error?.Code} {response.Error?.Message}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var payment = await paysafe.Payments.GetAsync(paymentId, cancellationToken: timeout.Token);
```

The request timeout and the base address are settings. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var paysafe = new PaysafeApiClient(new PaysafeApiSettings
{
    ApiKey = apiKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

```csharp
var verifier = new PaysafeWebhookVerifier(webhookSecret);

if (verifier.Verify(signatureHeader, body))
{
    var webhook = PaysafeWebhookVerifier.Parse(body);
    Console.WriteLine($"{webhook.EventName}: {webhook.ResourceId}");
}
```

`PaysafeWebhookEventNames` holds the event names Paysafe documents, the values of `EventName`.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var paysafe = new PaysafeApiClient(new PaysafeApiSettings { ApiKey = apiKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your API key, card data and personal data. Do not write them to logs as they
> are.

## Running the tests

The unit tests need no Paysafe account:

```
dotnet test PaymentProviders.Api.Paysafe.UnitTests
```


The integration tests call the Paysafe test platform. Provide the private API key (`username:password`) through the
`PAYSAFE_API_KEY` environment variable (or a JSON file with an `apiKey` member, named by `PAYSAFE_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.Paysafe.IntegrationTests
```

Without a key these tests are skipped. The webhook test additionally needs `WEBHOOK_INBOX_URL`, `WEBHOOK_INBOX_TOKEN`,
`PAYSAFE_ACCOUNT_ID`, `PAYSAFE_WEBHOOK_SECRET` and `PAYSAFE_WEBHOOK_CHANNEL`, the channel the webhook set in the
Business Portal points to: it creates a payment handle, waits for the real delivery and checks its signature.

Every endpoint of the client is called, or listed with the reason in `SandboxLimits.cs`; the run writes
`endpoints.txt` with one line per endpoint, and the endpoints badge above is built from it. Webhook event names that a
test cannot trigger are listed with their reason in `WebhookLimits.cs`.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because a Paysafe sandbox account was requested, but no response has arrived. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](https://git.lytvyn.org/payments/api/paysafe/-/blob/main/LICENSE)
