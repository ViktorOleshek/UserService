using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using UserService.Domain.Abstraction.Services;

namespace UserService.Infrastructure.Services;

public class AuthServiceClient : IAuthServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthServiceClient> _logger;
    private readonly string _authServiceUrl;

    public AuthServiceClient(HttpClient httpClient, ILogger<AuthServiceClient> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _authServiceUrl = configuration["Services:AuthService:Url"] ?? "https://localhost:7001";
    }

    public async Task<bool> CreateUserAsync(int userId, string login, string role, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating user in AuthService: {UserId}, {Login}, {Role}", userId, login, role);

            var payload = new { userId, login, role };
            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync($"{_authServiceUrl}/api/auth/sync/create", content, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully created user in AuthService: {UserId}", userId);
                return true;
            }
            
            _logger.LogError("Failed to create user in AuthService: {UserId}, Status: {StatusCode}", userId, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating user in AuthService: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(int userId, string login, string role, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating user in AuthService: {UserId}, {Login}, {Role}", userId, login, role);

            var payload = new { userId, login, role };
            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync($"{_authServiceUrl}/api/auth/sync/update", content, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully updated user in AuthService: {UserId}", userId);
                return true;
            }
            
            _logger.LogError("Failed to update user in AuthService: {UserId}, Status: {StatusCode}", userId, response.StatusCode);
            return false;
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
            _logger.LogInformation("Deleting user in AuthService: {UserId}", userId);

            var response = await _httpClient.DeleteAsync($"{_authServiceUrl}/api/auth/sync/delete/{userId}", cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully deleted user in AuthService: {UserId}", userId);
                return true;
            }
            
            _logger.LogError("Failed to delete user in AuthService: {UserId}, Status: {StatusCode}", userId, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting user in AuthService: {UserId}", userId);
            return false;
        }
    }
}
