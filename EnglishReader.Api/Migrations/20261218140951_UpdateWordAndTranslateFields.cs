using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnglishReader.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWordAndTranslateFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Words",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Words",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Words",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Words",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Words",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Words");

            migrationBuilder.DropColumn(
                name: "OrderBy",
                table: "Translates");

            migrationBuilder.RenameColumn(
                name: "LastPracticedDate",
                table: "Words",
                newName: "DateAdded");

            migrationBuilder.AddColumn<bool>(
                name: "isPracticed",
                table: "Words",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isPracticed",
                table: "Words");

            migrationBuilder.RenameColumn(
                name: "DateAdded",
                table: "Words",
                newName: "LastPracticedDate");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Words",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OrderBy",
                table: "Translates",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
        }
    }
}
