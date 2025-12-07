using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Infrastructure.DependencyInjection
{
    // TODO: Add extension method AddInfrastructure for IServiceCollection.
    // public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    //
    // Inside:
    // - Configure DbContextFactory<BillingDbContext> with SQL Server connection string "BillingDb".
    // - Register repositories and services:
    //     services.AddScoped<ICurrencyRepository, CurrencyRepository>();
    // - Register HttpClient for ChargebeeClient:
    //     services.AddHttpClient<IChargebeeClient, ChargebeeClient>();
    // - (Optional) configure NLog logging if needed.
    public static class InfrastructureServiceCollectionExtensions
    {
    }
}
