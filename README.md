# Paysafe Payments API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fpaysafe?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paysafe/-/pipelines)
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

Copy the private API key (`username:password`) from the Business Portal under *Developer → API Keys*.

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

## Webhooks

```csharp
var verifier = new PaysafeWebhookVerifier(webhookSecret);

if (verifier.Verify(signatureHeader, body))
{
    var webhook = PaysafeWebhookVerifier.Parse(body);
    Console.WriteLine($"{webhook.EventName}: {webhook.ResourceId}");
}
```

## License

MIT. See [LICENSE](LICENSE).
