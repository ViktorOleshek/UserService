using UserService.Api.Extensions;
using UserService.Api.Grpc;
using UserService.Api.Middleware;
using UserService.Application.Extensions;
using UserService.Infrastructure.Extensions;
using UserService.Persistence.Extensions;
using UserService.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using MediatR;
using UserService.Application.Commands.CreateUser;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
// Add services to the container.

services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
services.AddOpenApi();

// Add gRPC services
services.AddGrpc();
services.AddGrpcReflection();

// Add health checks
services.AddHealthChecks();

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

// Add OpenTelemetry
services.AddOpenTelemetry()
    .WithTracing(builder =>
    {
        builder
            .SetResourceBuilder(ResourceBuilder.CreateDefault()
                .AddService("UserService", "1.0.0"))
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
                options.Filter = httpContext =>
                {
                    // Don't trace health checks
                    return !httpContext.Request.Path.Value?.Contains("/health") == true;
                };
            })
            .AddHttpClientInstrumentation()
            .AddGrpcClientInstrumentation()
            .AddSource("Grpc.AspNetCore.Server")
            .AddSource("Grpc.Net.Client")
            .AddEntityFrameworkCoreInstrumentation(options =>
            {
                options.SetDbStatementForText = true;
                options.SetDbStatementForStoredProcedure = true;
            })
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "http://localhost:4317");
            });
    });

var app = builder.Build();

// Apply database migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    context.Database.Migrate();
    
    // Seed initial users if database is empty
    if (!context.Users.Any())
    {
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        
        var seedUsers = new[]
        {
            new { FullName = "adminUser", Email = "adminUser@gmail.com", Login = "adminUser", Phone = "9876543210", Password = "Qwe123123*", Role = "Admin" },
            new { FullName = "studentUser", Email = "studentUser@gmail.com", Login = "studentUser", Phone = "1234567890", Password = "Qwe123123*", Role = "Student" },
            new { FullName = "teacherUser", Email = "teacherUser@gmail.com", Login = "teacherUser", Phone = "0987654321", Password = "Qwe123123*", Role = "Teacher" },
            new { FullName = "parentUser", Email = "parentUser@gmail.com", Login = "parentUser", Phone = "1122334455", Password = "Qwe123123*", Role = "Parent" }
        };
        
        foreach (var seedUser in seedUsers)
        {
            try
            {
                var command = new CreateUserCommand(
                    seedUser.FullName,
                    seedUser.Email,
                    seedUser.Login,
                    seedUser.Password,
                    seedUser.Phone,
                    seedUser.Role,
                    null);
                
                var result = await mediator.Send(command);
                
                if (result.IsSuccess)
                {
                    Console.WriteLine($"Successfully seeded user: {seedUser.Login} ({seedUser.Role})");
                }
                else
                {
                    Console.WriteLine($"Failed to seed user {seedUser.Login}: {result.Errors.FirstOrDefault()?.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while seeding user {seedUser.Login}: {ex.Message}");
            }
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapGrpcReflectionService();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserService API v1");
        c.RoutePrefix = string.Empty;
    });
}

// Only use HTTPS redirection in development
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map gRPC services
app.MapGrpcService<UserGrpcService>();

// Map health check endpoint
app.MapHealthChecks("/health");

app.Run();
