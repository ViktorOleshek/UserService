using UserService.Domain.Abstraction.Repositories;
using UserService.Persistence.Data;

namespace UserService.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly UserDbContext _db;
    public UnitOfWork(UserDbContext db, IUserRepository users)
    {
        _db = db;
        Users = users;
    }

    public IUserRepository Users { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}


