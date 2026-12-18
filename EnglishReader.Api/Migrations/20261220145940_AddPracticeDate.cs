using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishReader.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPracticeDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "PracticeDate",
                table: "Words",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PracticeDate",
                table: "Words");
        }
    }
}
