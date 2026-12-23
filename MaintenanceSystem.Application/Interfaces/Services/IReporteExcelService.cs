
namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IReporteExcelService
{
    Task<byte[]> ExportarReporteSemanalPorPlantaAsync(int idPeriodo,int idPlanta,CancellationToken cancellationToken = default);
}
