using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScreenSound.Migrations
{
    /// <inheritdoc />
    public partial class PopularTabela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData("Artistas", new string[] { "Nome", "Bio", "FotoPerfil" }, new object[] { "Queen", "Queen foi uma banda britânica de rock, fundada em 1970 e ativa, sob sua formação clássica, até 1991.", "https://encrypted-tbn1.gstatic.com/images?q=tbn:ANd9GcQLgYmbXdTNaGKAZxxlaqIh5hD0Al-PWfQdpg5-Wa1pssgPGyUqhceAN6jeXWPHZsL-d94W6Fh5JXDDozD3fd96gtRdNU4sEWM_0shr-w"});

            migrationBuilder.InsertData("Artistas", new string[] { "Nome", "Bio", "FotoPerfil" }, new object[] { "The Beatles", "The Beatles foi uma banda britânica de rock formada em Liverpool em 1960, considerada uma das mais influentes da história da música.", "https://upload.wikimedia.org/wikipedia/commons/thumb/d/df/The_Fabs.JPG/800px-The_Fabs.JPG" });

            migrationBuilder.InsertData("Artistas", new string[] { "Nome", "Bio", "FotoPerfil" }, new object[] { "Pink Floyd", "Pink Floyd foi uma banda de rock progressivo britânica, conhecida por suas composições filosóficas e performances visuais inovadoras.", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5c/Pink_Floyd_-_all_members.jpg/800px-Pink_Floyd_-_all_members.jpg" });

            migrationBuilder.InsertData("Artistas", new string[] { "Nome", "Bio", "FotoPerfil" }, new object[] { "Nirvana", "Nirvana foi uma banda norte-americana de rock alternativo formada em 1987, considerada um dos maiores expoentes do movimento grunge.", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/77/Nirvana_around_1992.jpg/800px-Nirvana_around_1992.jpg" });

            migrationBuilder.InsertData("Artistas", new string[] { "Nome", "Bio", "FotoPerfil" }, new object[] { "Metallica", "Metallica é uma banda norte-americana de heavy metal formada em 1981, conhecida por sua velocidade, agressividade e impacto duradouro no gênero.", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f8/Metallica_at_The_O2_London_2008.jpg/800px-Metallica_at_The_O2_London_2008.jpg" });
        }



        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Artistas");
        }
    }
}
