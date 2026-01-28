using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TecnicoFutebol.Migrations
{
    public partial class populaDad : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Jogadores",
                columns: new[] { "JogadorId", "Nome", "Camisa", "OVR", "Posicao" },
                values: new object[,]
                {
                    { 1, "Yuri Alberto", 9, 78.5f, "Ata" },
                    { 2, "Roger Guedes", 123, 72.9f, "Ata" },
                    { 3, "Hugo Souza", 1, 77.0f, "Gol" },
                    { 4, "Matheuzinho", 2, 74.0f, "Lat" },
                    { 5, "Matheus Bidu", 21, 72.0f, "Lat" },
                    { 6, "Craque Neto", 10, 92.1f, "Mei" },
                    { 7, "Sócrates", 8, 97.1f, "Mei" },
                    { 8, "Marcelinho Carioca", 7, 93.2f, "Mei" },
                    { 9, "Gustavo Henrique", 13, 76.3f, "Zag" }
                });

            migrationBuilder.InsertData(
                table: "Escalacao",
                columns: new[] { "EscalacaoId", "OVRGeral" },
                values: new object[] { 1, 79.5f });

           
            migrationBuilder.InsertData(
                table: "escalacaojogador",
                columns: new[] { "EscalacaoId", "JogadoresJogadorId" },
                values: new object[] { 1, 9 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "escalacaojogador", keyColumns: new[] { "EscalacaoId", "JogadoresJogadorId" }, keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(table: "Escalacao", keyColumn: "EscalacaoId", keyValue: 1);

            for (int i = 1; i <= 9; i++)
            {
                migrationBuilder.DeleteData(table: "Jogadores", keyColumn: "JogadorId", keyValue: i);
            }
        }
    }
}