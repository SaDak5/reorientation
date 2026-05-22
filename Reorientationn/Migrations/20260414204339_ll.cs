using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reorientationn.Migrations
{
    /// <inheritdoc />
    public partial class ll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Formule",
                table: "Parcours");

            migrationBuilder.RenameColumn(
                name: "TypeBacCible",
                table: "Parcours",
                newName: "FormuleJson");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FormuleJson",
                table: "Parcours",
                newName: "TypeBacCible");

            migrationBuilder.AddColumn<string>(
                name: "Formule",
                table: "Parcours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
