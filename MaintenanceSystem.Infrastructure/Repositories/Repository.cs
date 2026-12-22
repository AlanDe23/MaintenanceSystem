using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class Repository<TEntity> : IRepository<TEntity>  where TEntity : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> ObtenerPorIdAsync(object[] claves,CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(claves, cancellationToken);
    }

    public async Task<List<TEntity>> ObtenerTodosAsync(  CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public async Task AgregarAsync( TEntity entidad, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entidad, cancellationToken);
    }

    public void Actualizar(TEntity entidad)
    {
        _dbSet.Update(entidad);
    }

    public void Eliminar(TEntity entidad)
    {
        _dbSet.Remove(entidad);
    }
}