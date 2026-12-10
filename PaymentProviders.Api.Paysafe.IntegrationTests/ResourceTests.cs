namespace PaymentProviders.Api.Paysafe.IntegrationTests;

public class MonitorTests : TestsBase
{
	[Test]
	public async Task Monitor_ReportsTheServiceStatus() =>
		Assert.That(Ok(await Api.Monitor.GetAsync()).Status, Is.Not.Empty);

	[Test]
	public async Task PaymentMethods_AreLookedUpForACurrency() =>
		Ok(await Api.PaymentMethods.LookupAsync("USD"));
}

public class CustomersTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedReadFoundUpdatedAndDeleted()
	{
		var customer = await CreateCustomerAsync();
		try
		{
			Assert.That(Ok(await Api.Customers.GetAsync(customer.Id!)).Id, Is.EqualTo(customer.Id));

			var found = Ok(await Api.Customers.GetByMerchantCustomerIdAsync(new CustomersGetByMerchantCustomerIdOptions { MerchantCustomerId = customer.MerchantCustomerId }));
			Assert.That(found.Id, Is.EqualTo(customer.Id));

			var updated = Ok(await Api.Customers.UpdateAsync(customer.Id!, new CustomerRequest { FirstName = "Janet" }));
			Assert.That(updated.FirstName, Is.EqualTo("Janet"));
		}
		finally
		{
			Ok(await Api.Customers.DeleteAsync(customer.Id!));
		}
	}

	[Test]
	public async Task Address_IsCreatedReadUpdatedAndDeleted()
	{
		var customer = await CreateCustomerAsync();
		try
		{
			var address = Ok(await Api.CustomerAddresses.CreateAsync(customer.Id!, new Address
			{
				NickName = "home",
				Street = "1 Main Street",
				City = "Springfield",
				State = "CA",
				Country = "US",
				Zip = "90001"
			}));
			Assert.That(Ok(await Api.CustomerAddresses.GetAsync(customer.Id!, address.Id!)).Id, Is.EqualTo(address.Id));

			Ok(await Api.CustomerAddresses.UpdateAsync(customer.Id!, address.Id!, new Address
			{
				NickName = "work",
				Street = "2 Main Street",
				City = "Springfield",
				State = "CA",
				Country = "US",
				Zip = "90001"
			}));
			Ok(await Api.CustomerAddresses.DeleteAsync(customer.Id!, address.Id!));
		}
		finally
		{
			Ok(await Api.Customers.DeleteAsync(customer.Id!));
		}
	}

	[Test]
	public async Task SingleUseCustomerToken_IsCreatedAndRead()
	{
		var customer = await CreateCustomerAsync();
		try
		{
			var token = Ok(await Api.SingleUseCustomerTokens.CreateAsync(customer.Id!, new SingleUseCustomerTokenRequest
			{
				MerchantRefNum = Unique("token"),
				PaymentType = new List<string> { "CARD" }
			}));
			Assert.That(Ok(await Api.SingleUseCustomerTokens.GetAsync(token.Id!)).Id, Is.EqualTo(token.Id));
		}
		finally
		{
			Ok(await Api.Customers.DeleteAsync(customer.Id!));
		}
	}

	[Test]
	public async Task UnknownCustomer_IsRefused() => Refused(await Api.Customers.GetAsync("00000000-0000-0000-0000-000000000000"));
}

public class ListTests : TestsBase
{
	[Test]
	public async Task PaymentHandles_AreListed() => Ok(await Api.PaymentHandles.ListAsync());

	[Test]
	public async Task Payments_AreListed() => Ok(await Api.Payments.ListAsync());

	[Test]
	public async Task Settlements_AreListed() => Ok(await Api.Settlements.ListAsync());

	[Test]
	public async Task Refunds_AreListed() => Ok(await Api.Refunds.ListAsync());

	[Test]
	public async Task Verifications_AreListed() => Ok(await Api.Verifications.ListAsync());

	[Test]
	public async Task VoidAuthorizations_AreListed() => Ok(await Api.VoidAuthorizations.ListAsync());

	[Test]
	public async Task OriginalCredits_AreListed() => Ok(await Api.OriginalCredits.ListAsync());

	[Test]
	public async Task StandaloneCredits_AreListed() => Ok(await Api.StandaloneCredits.ListAsync());
}
