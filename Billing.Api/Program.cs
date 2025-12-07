
var builder = WebApplication.CreateBuilder(args);

// TODO: Configure services for clean architecture:
// - AddControllers()
// - AddEndpointsApiExplorer() + AddSwaggerGen()
// - Configure DbContextFactory< BillingDbContext > with SQL Server connection string from configuration.
// - AddAutoMapper for all assemblies.
// - AddScoped repositories and services (ICurrencyRepository, ICurrencyService, IChargebeeClient).
// - AddAuthentication with JWT bearer using Microsoft Identity and code-first DbContext.
// - AddAuthorization.
// - AddCors policy "Default" that allows front-end origin.
// - AddRateLimiter (fixed window or token bucket) to limit number of requests per IP.
// - AddAntiforgery for CSRF protection if cookies are used.
// - AddNLog as logging provider.
// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();

// TODO: Configure middleware pipeline:
// - UseSwagger / UseSwaggerUI in Development.
// - UseHttpsRedirection.
// - UseCors("Default").
// - UseRateLimiter().
// - UseAuthentication().
// - UseAuthorization().
// - MapControllers().

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
