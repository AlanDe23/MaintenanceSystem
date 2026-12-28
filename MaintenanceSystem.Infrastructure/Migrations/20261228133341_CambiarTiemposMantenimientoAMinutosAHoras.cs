
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaintenanceSystem.Infrastructure.Migrations
{
    public partial class CambiarTiemposMantenimientoAMinutosAHoras : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Eliminar restricciones CHECK anteriores.
            migrationBuilder.DropCheckConstraint(
                name: "CK_Actividades_TiempoReparacion",
                table: "ActividadesMantenimiento");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Actividades_TiempoParada",
                table: "ActividadesMantenimiento");

            // 2. Eliminar restricciones DEFAULT anteriores.
            migrationBuilder.Sql(@"
                ALTER TABLE ActividadesMantenimiento
                DROP CONSTRAINT [DF__Actividad__Tiemp__656C112C];

                ALTER TABLE ActividadesMantenimiento
                DROP CONSTRAINT [DF__Actividad__Tiemp__66603565];
            ");

            // 3. Renombrar columnas.
            migrationBuilder.RenameColumn(
                name: "TiempoReparacionMinutos",
                table: "ActividadesMantenimiento",
                newName: "TiempoReparacionHoras");

            migrationBuilder.RenameColumn(
                name: "TiempoParadaMinutos",
                table: "ActividadesMantenimiento",
                newName: "TiempoParadaHoras");

            // 4. Convertir los valores existentes de minutos a horas.
            migrationBuilder.Sql(@"
                UPDATE ActividadesMantenimiento
                SET
                    TiempoReparacionHoras = TiempoReparacionHoras / 60.0,
                    TiempoParadaHoras = TiempoParadaHoras / 60.0;
            ");

            // 5. Crear nuevamente las restricciones DEFAULT.
            migrationBuilder.Sql(@"
                ALTER TABLE ActividadesMantenimiento
                ADD CONSTRAINT DF_Actividades_TiempoReparacionHoras
                DEFAULT (0) FOR TiempoReparacionHoras;

                ALTER TABLE ActividadesMantenimiento
                ADD CONSTRAINT DF_Actividades_TiempoParadaHoras
                DEFAULT (0) FOR TiempoParadaHoras;
            ");

            // 6. Crear nuevamente las restricciones CHECK.
            migrationBuilder.AddCheckConstraint(
                name: "CK_Actividades_TiempoReparacion",
                table: "ActividadesMantenimiento",
                sql: "[TiempoReparacionHoras] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Actividades_TiempoParada",
                table: "ActividadesMantenimiento",
                sql: "[TiempoParadaHoras] >= 0");

            // 7. Crear índice de especialidad.
            // La columna y la llave foránea ya existen.
            migrationBuilder.CreateIndex(
                name: "IX_Tecnicos_IdEspecialidad",
                table: "Tecnicos",
                column: "IdEspecialidad");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Eliminar índice.
            migrationBuilder.DropIndex(
                name: "IX_Tecnicos_IdEspecialidad",
                table: "Tecnicos");

            // 2. Eliminar restricciones CHECK actuales.
            migrationBuilder.DropCheckConstraint(
                name: "CK_Actividades_TiempoReparacion",
                table: "ActividadesMantenimiento");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Actividades_TiempoParada",
                table: "ActividadesMantenimiento");

            // 3. Eliminar restricciones DEFAULT actuales.
            migrationBuilder.Sql(@"
                ALTER TABLE ActividadesMantenimiento
                DROP CONSTRAINT [DF_Actividades_TiempoReparacionHoras];

                ALTER TABLE ActividadesMantenimiento
                DROP CONSTRAINT [DF_Actividades_TiempoParadaHoras];
            ");

            // 4. Convertir nuevamente las horas a minutos.
            migrationBuilder.Sql(@"
                UPDATE ActividadesMantenimiento
                SET
                    TiempoReparacionHoras = TiempoReparacionHoras * 60.0,
                    TiempoParadaHoras = TiempoParadaHoras * 60.0;
            ");

            // 5. Restaurar nombres anteriores.
            migrationBuilder.RenameColumn(
                name: "TiempoReparacionHoras",
                table: "ActividadesMantenimiento",
                newName: "TiempoReparacionMinutos");

            migrationBuilder.RenameColumn(
                name: "TiempoParadaHoras",
                table: "ActividadesMantenimiento",
                newName: "TiempoParadaMinutos");

            // 6. Restaurar restricciones DEFAULT.
            migrationBuilder.Sql(@"
                ALTER TABLE ActividadesMantenimiento
                ADD CONSTRAINT DF_Actividades_TiempoReparacionMinutos
                DEFAULT (0) FOR TiempoReparacionMinutos;

                ALTER TABLE ActividadesMantenimiento
                ADD CONSTRAINT DF_Actividades_TiempoParadaMinutos
                DEFAULT (0) FOR TiempoParadaMinutos;
            ");

            // 7. Restaurar restricciones CHECK.
            migrationBuilder.AddCheckConstraint(
                name: "CK_Actividades_TiempoReparacion",
                table: "ActividadesMantenimiento",
                sql: "[TiempoReparacionMinutos] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Actividades_TiempoParada",
                table: "ActividadesMantenimiento",
                sql: "[TiempoParadaMinutos] >= 0");
        }
    }
}
