namespace UserService.Domain.Abstraction.Services;

public interface IAuthServiceClient
{
    Task<bool> CreateUserAsync(int userId, string login, string role, CancellationToken cancellationToken = default);
    Task<bool> UpdateUserAsync(int userId, string login, string role, CancellationToken cancellationToken = default);
    Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
}

public interface IAuthGrpcClient
{
    Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default);
}
