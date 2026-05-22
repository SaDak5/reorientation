using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reorientationn.Migrations
{
    /// <inheritdoc />
    public partial class editChanceReo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormulaScore",
                table: "Parcours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "PlusParcours",
                table: "ChancesReo",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "ScoreParcours",
                table: "ChancesReo",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormulaScore",
                table: "Parcours");

            migrationBuilder.DropColumn(
                name: "PlusParcours",
                table: "ChancesReo");

            migrationBuilder.DropColumn(
                name: "ScoreParcours",
                table: "ChancesReo");
        }
    }
}
