using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Infra.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Family = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Arts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    FinishedAt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArtImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsMain = table.Column<bool>(type: "bit", nullable: false),
                    ArtId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArtImages_Arts_ArtId",
                        column: x => x.ArtId,
                        principalTable: "Arts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Arts",
                columns: new[] { "Id", "CreatedAt", "Description", "FinishedAt", "ProjectName" },
                values: new object[,]
                {
                    { 1, new DateOnly(2025, 12, 17), "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", new DateOnly(2025, 12, 17), "درخت مشهد" },
                    { 2, new DateOnly(2025, 12, 17), "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", new DateOnly(2025, 12, 17), "شیر سفید" },
                    { 3, new DateOnly(2025, 12, 17), "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", new DateOnly(2025, 12, 17), "فیل" }
                });

            migrationBuilder.InsertData(
                table: "ArtImages",
                columns: new[] { "Id", "ArtId", "ImagePath", "IsMain" },
                values: new object[,]
                {
                    { 1, 1, "Arts/Tree3.jpg", true },
                    { 2, 1, "Arts/Tree4.jpg", false },
                    { 3, 1, "Arts/Tree.jpg", false },
                    { 4, 1, "Arts/Tree2.jpg", false },
                    { 5, 2, "Arts/Shir.JPG", true },
                    { 6, 2, "Arts/Shir2.JPG", false },
                    { 7, 3, "Arts/Fiel.jpg", true },
                    { 8, 3, "Arts/Fiel2.jpg", false }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArtImages_ArtId_IsMain",
                table: "ArtImages",
                columns: new[] { "ArtId", "IsMain" },
                unique: true,
                filter: "[IsMain] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "ArtImages");

            migrationBuilder.DropTable(
                name: "Arts");
        }
    }
}
