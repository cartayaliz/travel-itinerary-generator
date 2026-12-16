using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turist.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarParametrosGeneracionItinerario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadSolicitada",
                table: "Itinerarios",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoberturaCategoriasMinima",
                table: "Itinerarios",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraInicio",
                table: "Itinerarios",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HorarioCierre",
                table: "Itinerarios",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NivelEsfuerzoMaximo",
                table: "Itinerarios",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TiposActividadPermitidos",
                table: "Itinerarios",
                type: "text",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadSolicitada",
                table: "Itinerarios");

            migrationBuilder.DropColumn(
                name: "CoberturaCategoriasMinima",
                table: "Itinerarios");

            migrationBuilder.DropColumn(
                name: "HoraInicio",
                table: "Itinerarios");

            migrationBuilder.DropColumn(
                name: "HorarioCierre",
                table: "Itinerarios");

            migrationBuilder.DropColumn(
                name: "NivelEsfuerzoMaximo",
                table: "Itinerarios");

            migrationBuilder.DropColumn(
                name: "TiposActividadPermitidos",
                table: "Itinerarios");
        }
    }
}
