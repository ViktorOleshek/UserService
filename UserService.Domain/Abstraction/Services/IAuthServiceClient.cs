namespace UserService.Domain.Abstraction.Services;

public interface IAuthGrpcClient
{
    Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default);
    Task<(string? Login, string? Role)> GetUserInfoAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> CreateUserAsync(int userId, string login, string password, string role, CancellationToken cancellationToken = default);
    Task<bool> UpdateUserAsync(int userId, string login, string password, string role, CancellationToken cancellationToken = default);
    Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
}
