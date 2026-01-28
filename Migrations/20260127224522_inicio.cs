using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TecnicoFutebol.Migrations
{
    /// <inheritdoc />
    public partial class inicio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Escalacao",
                columns: table => new
                {
                    EscalacaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OVRGeral = table.Column<float>(type: "float", nullable: false),
                    JogadorCamisa = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escalacao", x => x.EscalacaoId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Jogadores",
                columns: table => new
                {
                    JogadorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Camisa = table.Column<int>(type: "int", nullable: false),
                    OVR = table.Column<float>(type: "float", nullable: false),
                    Posicao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jogadores", x => x.JogadorId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EscalacaoJogador",
                columns: table => new
                {
                    EscalacaoId = table.Column<int>(type: "int", nullable: false),
                    JogadoresJogadorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalacaoJogador", x => new { x.EscalacaoId, x.JogadoresJogadorId });
                    table.ForeignKey(
                        name: "FK_EscalacaoJogador_Escalacao_EscalacaoId",
                        column: x => x.EscalacaoId,
                        principalTable: "Escalacao",
                        principalColumn: "EscalacaoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EscalacaoJogador_Jogadores_JogadoresJogadorId",
                        column: x => x.JogadoresJogadorId,
                        principalTable: "Jogadores",
                        principalColumn: "JogadorId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_EscalacaoJogador_JogadoresJogadorId",
                table: "EscalacaoJogador",
                column: "JogadoresJogadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogadores_Camisa",
                table: "Jogadores",
                column: "Camisa",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EscalacaoJogador");

            migrationBuilder.DropTable(
                name: "Escalacao");

            migrationBuilder.DropTable(
                name: "Jogadores");
        }
    }
}
