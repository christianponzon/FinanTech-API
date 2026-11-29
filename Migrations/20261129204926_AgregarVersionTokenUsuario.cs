using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinanTech.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarVersionTokenUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VersionToken",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VersionToken",
                table: "Usuarios");
        }
    }
}
