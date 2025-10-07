using UserService.Domain.Entities;

namespace UserService.Domain.Abstraction.Repositories;

public interface IUserRepository : IRepository<User, int>
{
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}


