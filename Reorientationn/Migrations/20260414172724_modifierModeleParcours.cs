using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reorientationn.Migrations
{
    /// <inheritdoc />
    public partial class modifierModeleParcours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Formule",
                table: "Parcours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TypeBacCible",
                table: "Parcours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Formule",
                table: "Parcours");

            migrationBuilder.DropColumn(
                name: "TypeBacCible",
                table: "Parcours");
        }
    }
}
