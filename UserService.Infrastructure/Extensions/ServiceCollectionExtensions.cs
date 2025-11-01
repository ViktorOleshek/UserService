using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Domain.Abstraction.Services;
using UserService.Infrastructure.Services;

namespace UserService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions();
        services.AddHttpClient<IAuthServiceClient, AuthServiceClient>();
        services.AddScoped<IAuthGrpcClient, AuthGrpcClient>();
        return services;
    }
}
