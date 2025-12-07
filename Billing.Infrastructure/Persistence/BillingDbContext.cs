using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Infrastructure.Persistence;

// TODO: Implement EF Core DbContext for the billing system.
// Requirements:
// - Class name: BillingDbContext : DbContext
// - Expose DbSet<Currency> Currencies.
// - Constructor with DbContextOptions<BillingDbContext> options and call base(options).
// - In OnModelCreating configure Currency:
//   - Id: HasMaxLength(40), IsRequired.
//   - CurrencyCode: HasMaxLength(3), IsRequired.
//   - ManualExchangeRate: HasMaxLength(20).
//   - Enabled default true, IsBaseCurrency default false.
// Flueant API example:
// Confingure<EntityType> as sub class
public class BillingDbContext : DbContext
{
}
