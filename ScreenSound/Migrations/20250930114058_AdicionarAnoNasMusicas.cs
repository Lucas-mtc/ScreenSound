using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScreenSound.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarAnoNasMusicas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData("Musicas", new[] { "Nome", "AnoLancamento" }, new object[] { "Bohemian Rhapsody", 1975 });
            migrationBuilder.InsertData("Musicas", new[] { "Nome", "AnoLancamento" }, new object[] { "Hey Jude", 1968 });
            migrationBuilder.InsertData("Musicas", new[] { "Nome", "AnoLancamento" }, new object[] { "Another Brick in the Wall", 1979 });
            migrationBuilder.InsertData("Musicas", new[] { "Nome", "AnoLancamento" }, new object[] { "Smells Like Teen Spirit", 1991 });
            migrationBuilder.InsertData("Musicas", new[] { "Nome", "AnoLancamento" }, new object[] { "Enter Sandman", 1991 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Musicas");
        }
    }
}
