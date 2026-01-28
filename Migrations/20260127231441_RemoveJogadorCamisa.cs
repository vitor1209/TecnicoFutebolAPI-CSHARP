using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TecnicoFutebol.Migrations
{
    /// <inheritdoc />
    public partial class RemoveJogadorCamisa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JogadorCamisa",
                table: "Escalacao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JogadorCamisa",
                table: "Escalacao",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
