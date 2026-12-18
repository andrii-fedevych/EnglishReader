using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnglishReader.Api.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WordText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EnglishSentences = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    UkrainianSentences = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    Transcription = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: false),
                    Audio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    LastPracticedDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Translates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TranslateText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrderBy = table.Column<int>(type: "int", nullable: false),
                    WordId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Translates_Words_WordId",
                        column: x => x.WordId,
                        principalTable: "Words",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Words",
                columns: new[] { "Id", "Audio", "EnglishSentences", "LastPracticedDate", "Level", "Transcription", "UkrainianSentences", "WordText" },
                values: new object[,]
                {
                    { 1, "", "I eat an apple every morning.", new DateOnly(2026, 1, 1), 0, "/ˈæp.əl/", "Я їм яблуко щоранку.", "apple" },
                    { 2, "", "She is reading a book.", new DateOnly(2026, 1, 2), 1, "/bʊk/", "Вона читає книгу.", "book" },
                    { 3, "", "I run in the park every day.", new DateOnly(2026, 1, 3), 2, "/rʌn/", "Я бігаю в парку щодня.", "run" },
                    { 4, "", "What a beautiful day!", new DateOnly(2026, 1, 4), 0, "/ˈbjuː.tɪ.fəl/", "Який гарний день!", "beautiful" },
                    { 5, "", "They live in a big house.", new DateOnly(2026, 1, 5), 1, "/haʊs/", "Вони живуть у великому будинку.", "house" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "OrderBy", "TranslateText", "WordId" },
                values: new object[,]
                {
                    { 1, 1, "яблуко", 1 },
                    { 2, 1, "книга", 2 },
                    { 3, 2, "бронювати", 2 },
                    { 4, 1, "бігти", 3 },
                    { 5, 2, "керувати", 3 },
                    { 6, 3, "працювати (про механізм)", 3 },
                    { 7, 1, "гарний", 4 },
                    { 8, 2, "красивий", 4 },
                    { 9, 1, "будинок", 5 },
                    { 10, 2, "дім", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Translates_WordId",
                table: "Translates",
                column: "WordId");

            migrationBuilder.CreateIndex(
                name: "IX_Words_WordText",
                table: "Words",
                column: "WordText",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Translates");

            migrationBuilder.DropTable(
                name: "Words");
        }
    }
}
