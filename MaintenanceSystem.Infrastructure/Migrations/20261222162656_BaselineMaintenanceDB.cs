using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaintenanceSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BaselineMaintenanceDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // La base de datos ya fue creada mediante SQL Server.
            // Esta migración registra la estructura inicial existente.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se eliminan las tablas porque ya existían antes
            // de comenzar a utilizar EF Core Migrations.
        }
    }
}
