using Grpc.Net.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Protos.Auth;
using UserService.Domain.Abstraction.Services;

namespace UserService.Infrastructure.Services;

public class AuthGrpcClient : IAuthGrpcClient
{
    private readonly ILogger<AuthGrpcClient> _logger;
    private readonly string _authServiceUrl;

    public AuthGrpcClient(ILogger<AuthGrpcClient> logger, IConfiguration configuration)
    {
        _logger = logger;
        _authServiceUrl = configuration["Services:AuthService:GrpcUrl"] ?? "https://localhost:7001";
    }

    public async Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting user role from AuthService for userId: {UserId}", userId);

            using var channel = GrpcChannel.ForAddress(_authServiceUrl);
            var client = new AuthService.AuthServiceClient(channel);
            
            var request = new GetUserRoleRequest { UserId = userId };
            var response = await client.GetUserRoleAsync(request, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Retrieved role for userId: {UserId}, role: {Role}", userId, response.Role);
            return response.Role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting user role from AuthService for userId: {UserId}", userId);
            return null;
        }
    }
}
