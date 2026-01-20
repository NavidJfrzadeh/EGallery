using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infra.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class MessageEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProjectName",
                table: "Arts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImagePath",
                value: "\\Arts\\Tree3.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagePath",
                value: "\\Arts\\Tree4.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "\\Arts\\Tree.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImagePath",
                value: "\\Arts\\Tree2.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImagePath",
                value: "\\Arts\\Shir.JPG");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "\\Arts\\Shir2.JPG");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImagePath",
                value: "\\Arts\\Fiel.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "\\Arts\\Fiel2.jpg");

            migrationBuilder.UpdateData(
                table: "Arts",
                keyColumn: "Id",
                keyValue: 1,
                column: "CityName",
                value: "تهران");

            migrationBuilder.UpdateData(
                table: "Arts",
                keyColumn: "Id",
                keyValue: 2,
                column: "CityName",
                value: "تهران");

            migrationBuilder.UpdateData(
                table: "Arts",
                keyColumn: "Id",
                keyValue: 3,
                column: "CityName",
                value: "تهران");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropColumn(
                name: "CityName",
                table: "Arts");

            migrationBuilder.AlterColumn<string>(
                name: "ProjectName",
                table: "Arts",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImagePath",
                value: "Arts/Tree3.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagePath",
                value: "Arts/Tree4.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "Arts/Tree.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImagePath",
                value: "Arts/Tree2.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImagePath",
                value: "Arts/Shir.JPG");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "Arts/Shir2.JPG");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImagePath",
                value: "Arts/Fiel.jpg");

            migrationBuilder.UpdateData(
                table: "ArtImages",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "Arts/Fiel2.jpg");
        }
    }
}
