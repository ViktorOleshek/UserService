using Microsoft.EntityFrameworkCore;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Entities;
using UserService.Persistence.Data;

namespace UserService.Persistence.Repositories;

public class UserRepository : BaseRepository<User, int>, IUserRepository
{
    public UserRepository(UserDbContext db) : base(db) { }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => Set.AnyAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Set.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken)!;
}


