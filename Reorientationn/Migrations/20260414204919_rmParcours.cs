using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reorientationn.Migrations
{
    /// <inheritdoc />
    public partial class rmParcours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormuleJson",
                table: "Parcours");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormuleJson",
                table: "Parcours",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
