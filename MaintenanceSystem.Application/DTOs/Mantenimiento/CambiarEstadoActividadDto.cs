using System.ComponentModel.DataAnnotations;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;

public class CambiarEstadoActividadDto
{
    [Range(
        (int)EstadoActividad.Pendiente,
        (int)EstadoActividad.Completada,
        ErrorMessage = "El estado seleccionado no es válido."
    )]
    public EstadoActividad Estado { get; set; }
}