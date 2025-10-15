using Microsoft.OpenApi.Models;

namespace UserService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        AddSwagger(services);

        return services;
    }


    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "UserService API",
                Version = "v1",
                Description = "API for managing users",
                Contact = new OpenApiContact
                {
                    Name = "UserService Team",
                    Email = "support@gradeservice.com"
                }
            });
        });

        return services;
    }
}
