using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Billing.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        // GOAL (Application layer only):
        // This project is the Application layer of a Clean Architecture solution.
        // It must:
        // - Register AutoMapper for this assembly.
        // - Register MediatR for this assembly (Commands/Queries/Handlers).
        // - Optionally register FluentValidation validators.
        // - Expose a single extension method: AddApplicationServices(this IServiceCollection services).
        //
        // Do NOT configure:
        // - DbContext
        // - JWT, CORS, CSRF, Rate limiting
        // - Swagger, NLog
        // Those will be configured in Api/Infrastructure projects.
        //
        // Please implement the ApplicationServiceCollectionExtensions class accordingly.

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();
            services.AddAutoMapper(assembly);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            return services;
        }
    }
}
