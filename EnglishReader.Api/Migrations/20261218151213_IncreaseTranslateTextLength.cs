using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishReader.Api.Migrations
{
    /// <inheritdoc />
    public partial class IncreaseTranslateTextLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isPracticed",
                table: "Words",
                newName: "IsPracticed");

            migrationBuilder.AlterColumn<string>(
                name: "TranslateText",
                table: "Translates",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsPracticed",
                table: "Words",
                newName: "isPracticed");

            migrationBuilder.AlterColumn<string>(
                name: "TranslateText",
                table: "Translates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
