using MaintenanceSystem.Application.Interfaces;

namespace MaintenanceSystem.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    public Task<int> GuardarCambiosAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}