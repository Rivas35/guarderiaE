using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace guarderia.Migrations
{
    /// <inheritdoc />
    public partial class guarderia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Ninos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha_Nacimiento",
                table: "Ninos",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "PadreModelId",
                table: "Ninos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PadreModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Create_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PadreModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PagoModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Monto = table.Column<double>(type: "float", nullable: false),
                    AsignacionModelId = table.Column<int>(type: "int", nullable: false),
                    MetodoPago = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Create_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagoModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PagoModel_Asignaciones_AsignacionModelId",
                        column: x => x.AsignacionModelId,
                        principalTable: "Asignaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ninos_PadreModelId",
                table: "Ninos",
                column: "PadreModelId");

            migrationBuilder.CreateIndex(
                name: "IX_PagoModel_AsignacionModelId",
                table: "PagoModel",
                column: "AsignacionModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ninos_PadreModel_PadreModelId",
                table: "Ninos",
                column: "PadreModelId",
                principalTable: "PadreModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ninos_PadreModel_PadreModelId",
                table: "Ninos");

            migrationBuilder.DropTable(
                name: "PadreModel");

            migrationBuilder.DropTable(
                name: "PagoModel");

            migrationBuilder.DropIndex(
                name: "IX_Ninos_PadreModelId",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "PadreModelId",
                table: "Ninos");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Fecha_Nacimiento",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
