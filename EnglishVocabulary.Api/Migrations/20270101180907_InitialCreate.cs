using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnglishVocabulary.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Word",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WordText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Transcription = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateAdded = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Word", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Translate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TranslateText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WordId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Translate_Word_WordId",
                        column: x => x.WordId,
                        principalTable: "Word",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Word",
                columns: new[] { "Id", "DateAdded", "Kind", "Status", "Transcription", "WordText" },
                values: new object[,]
                {
                    { 1, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Word", "None", "/ˈæp.əl/", "apple" },
                    { 2, new DateTimeOffset(new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Word", "Today", "/bʊk/", "book" },
                    { 3, new DateTimeOffset(new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Word", "Practice", "/rʌn/", "run" },
                    { 4, new DateTimeOffset(new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phrase", "Today", "/lʊk ˈfɔː.wəd tuː/", "look forward to" },
                    { 5, new DateTimeOffset(new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phrase", "Practice", "/breɪk ði aɪs/", "break the ice" }
                });

            migrationBuilder.InsertData(
                table: "Translate",
                columns: new[] { "Id", "TranslateText", "WordId" },
                values: new object[,]
                {
                    { 1, "яблуко", 1 },
                    { 2, "книга", 2 },
                    { 3, "бронювати", 2 },
                    { 4, "бігти", 3 },
                    { 5, "керувати", 3 },
                    { 6, "працювати (про механізм)", 3 },
                    { 7, "з нетерпінням чекати", 4 },
                    { 8, "очікувати", 4 },
                    { 9, "розтопити лід", 5 },
                    { 10, "почати розмову", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Translate_WordId",
                table: "Translate",
                column: "WordId");

            migrationBuilder.CreateIndex(
                name: "IX_Word_WordText",
                table: "Word",
                column: "WordText",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Translate");

            migrationBuilder.DropTable(
                name: "Word");
        }
    }
}
