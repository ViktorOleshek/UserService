using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using UserService.Persistence.Data;
using UserService.Domain.Abstraction.Repositories;
using UserService.Persistence.Repositories;

namespace UserService.Persistence.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration? configuration = null)
    {
        if (configuration is not null)
        {
            var connectionString = configuration.GetConnectionString("UserDb");
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                services.AddDbContext<UserDbContext>(options => options.UseNpgsql(connectionString));
            }
        }

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
