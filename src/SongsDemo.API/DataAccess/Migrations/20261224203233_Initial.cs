using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SongsDemo.API.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261224203233_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "songs",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                artist = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                album = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                genre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                release_year = table.Column<int>(type: "integer", nullable: false),
                duration_seconds = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_songs", x => x.id);
            });

        migrationBuilder.InsertData(
            table: "songs",
            columns: new[] { "id", "album", "artist", "duration_seconds", "genre", "release_year", "title" },
            values: new object[,]
            {
                { 1, null, "Далер Назаров", 240, "Pop", 1985, "Чак-чаки борон" },
                { 2, null, "Муборакшо Мирзошоев", 270, "Rock", 1988, "Ай ёрум биё" },
                { 3, null, "Ҷӯрабек Муродов", 300, "Folk", 1980, "Ватан" },
                { 4, null, "Шабнами Сурайё", 255, "Pop", 2006, "Биё ки бурем боғ" },
                { 5, null, "Нигина Амонкулова", 245, "Folk", 2013, "Ту биё" },
                { 6, null, "Садриддин Наҷмиддин", 210, "Pop", 2023, "Ошиқатам" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "songs");
    }
}
