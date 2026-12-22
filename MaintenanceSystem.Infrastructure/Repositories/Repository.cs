
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> ObtenerPorIdAsync(object[] claves,CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(claves, cancellationToken);
    }

    public virtual async Task<List<TEntity>> ObtenerTodosAsync( CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task AgregarAsync( TEntity entidad, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entidad, cancellationToken);
    }

    public virtual void Actualizar(TEntity entidad)
    {
        _dbSet.Update(entidad);
    }

    public virtual void Eliminar(TEntity entidad)
    {
        _dbSet.Remove(entidad);
    }

    public virtual async Task<bool> ExisteAsync(int id)
    {
        return await _dbSet.FindAsync(id) is not null;
    }

    public virtual async Task<int> GuardarCambiosAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
