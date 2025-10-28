using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Web.API.Application.Interfaces;
using Web.API.Application.Services;
using Web.API.Domain.Interfaces;
using Web.API.Infrastructure.HealthChecks;
using Web.API.Infrastructure.Services;

namespace Web.API.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("IBGE", client =>
        {
            client.BaseAddress = new Uri("https://servicodados.ibge.gov.br/api/v1/");
        });
        
        services.AddScoped<IHttpClient, HttpClientService>();
        
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("Serviço está saudável"))
            .AddCheck<ApiHealthCheck>("api_ibge", tags: new[] { "api" });

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISyncService, SyncService>();
        services.AddScoped<IBGEApiService, IBGEApiService>();
        return services;
    }
}
