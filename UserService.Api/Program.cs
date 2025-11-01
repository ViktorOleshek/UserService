using UserService.Api.Extensions;
using UserService.Api.Grpc;
using UserService.Api.Middleware;
using UserService.Application.Extensions;
using UserService.Infrastructure.Extensions;
using UserService.Persistence.Extensions;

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

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

var app = builder.Build();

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

app.UseHttpsRedirection();

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map gRPC services
app.MapGrpcService<UserGrpcService>();

app.Run();
