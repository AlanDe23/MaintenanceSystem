namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> ObtenerPorIdAsync(object[] claves, CancellationToken cancellationToken = default);

    Task<List<TEntity>> ObtenerTodosAsync( CancellationToken cancellationToken = default);

    Task AgregarAsync(  TEntity entidad, CancellationToken cancellationToken = default);

    void Actualizar(TEntity entidad);

    void Eliminar(TEntity entidad);

 

    Task<bool> ExisteAsync(int id);  

}