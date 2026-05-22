using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reorientationn.Migrations
{
    /// <inheritdoc />
    public partial class ModifierTableCours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheminFichierPDF",
                table: "Cours");

            migrationBuilder.DropColumn(
                name: "DateAjoutPDF",
                table: "Cours");

            migrationBuilder.DropColumn(
                name: "TailleFichierPDF",
                table: "Cours");

            migrationBuilder.RenameColumn(
                name: "NomFichierPDF",
                table: "Cours",
                newName: "FichierPDF");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FichierPDF",
                table: "Cours",
                newName: "NomFichierPDF");

            migrationBuilder.AddColumn<string>(
                name: "CheminFichierPDF",
                table: "Cours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateAjoutPDF",
                table: "Cours",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TailleFichierPDF",
                table: "Cours",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
