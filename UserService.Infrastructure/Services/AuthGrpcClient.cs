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
        _authServiceUrl = configuration["GrpcServices:AuthServiceUrl"];
    }

    private GrpcChannel CreateChannel()
    {
        _logger.LogInformation("Creating gRPC channel to: {AuthServiceUrl}", _authServiceUrl);
        
        var httpHandler = new HttpClientHandler();
        httpHandler.ServerCertificateCustomValidationCallback = 
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            
        return GrpcChannel.ForAddress(_authServiceUrl, new GrpcChannelOptions
        {
            HttpHandler = httpHandler
        });
    }

    public async Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting user role from AuthService for userId: {UserId}", userId);

            using var channel = CreateChannel();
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

    public async Task<(string? Login, string? Role)> GetUserInfoAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting user info from AuthService for userId: {UserId}", userId);

            using var channel = CreateChannel();
            var client = new AuthService.AuthServiceClient(channel);
            
            var request = new GetUserInfoRequest { UserId = userId };
            var response = await client.GetUserInfoAsync(request, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Retrieved info for userId: {UserId}, login: {Login}, role: {Role}", userId, response.Login, response.Role);
            return (response.Login, response.Role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting user info from AuthService for userId: {UserId}", userId);
            return (null, null);
        }
    }

    public async Task<bool> CreateUserAsync(int userId, string login, string password, string role, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating user in AuthService via gRPC: {UserId}, {Login}, {Role}", userId, login, role);

            using var channel = CreateChannel();
            var client = new AuthService.AuthServiceClient(channel);
            
            var request = new CreateUserRequest
            {
                UserId = userId,
                Login = login,
                Password = password,
                Role = role
            };
            var response = await client.CreateUserAsync(request, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Successfully created user in AuthService: {UserId}", userId);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating user in AuthService: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(int userId, string login, string password, string role, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating user in AuthService via gRPC: {UserId}, {Login}, {Role}", userId, login, role);

            using var channel = CreateChannel();
            var client = new AuthService.AuthServiceClient(channel);
            
            var request = new UpdateUserRequest
            {
                UserId = userId,
                Login = login,
                Password = password,
                Role = role
            };
            var response = await client.UpdateUserAsync(request, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Successfully updated user in AuthService: {UserId}", userId);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating user in AuthService: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting user in AuthService via gRPC: {UserId}", userId);

            using var channel = CreateChannel();
            var client = new AuthService.AuthServiceClient(channel);
            
            var request = new DeleteUserRequest { UserId = userId };
            var response = await client.DeleteUserAsync(request, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Successfully deleted user in AuthService: {UserId}", userId);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting user in AuthService: {UserId}", userId);
            return false;
        }
    }
}
