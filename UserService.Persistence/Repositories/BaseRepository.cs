using Microsoft.EntityFrameworkCore;
using UserService.Domain.Abstraction.Repositories;
using UserService.Persistence.Data;

namespace UserService.Persistence.Repositories;

public abstract class BaseRepository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class
{
    protected readonly UserDbContext DbContext;
    protected readonly DbSet<TEntity> Set;

    protected BaseRepository(UserDbContext dbContext)
    {
        DbContext = dbContext;
        Set = DbContext.Set<TEntity>();
    }

    public virtual async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Set.ToListAsync(cancellationToken);

    public virtual Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
        => Set.FindAsync(new object? [] { id }, cancellationToken).AsTask();

    public virtual Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => Set.AddAsync(entity, cancellationToken).AsTask();

    public virtual void Update(TEntity entity) => Set.Update(entity);
    public virtual void Remove(TEntity entity) => Set.Remove(entity);
}


