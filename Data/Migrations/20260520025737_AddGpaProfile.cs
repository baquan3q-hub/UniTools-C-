using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniTools.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGpaProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GpaProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentGpa = table.Column<double>(type: "float", nullable: false),
                    CompletedCredits = table.Column<int>(type: "int", nullable: false),
                    TargetGpa = table.Column<double>(type: "float", nullable: false),
                    TotalCredits = table.Column<int>(type: "int", nullable: false),
                    TargetRank = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GpaProfiles", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GpaProfiles");
        }
    }
}
