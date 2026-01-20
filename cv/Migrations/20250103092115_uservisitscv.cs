using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class uservisitscv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserVisitsCV",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CVId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserVisitsCV", x => new { x.UserId, x.CVId });
                    table.ForeignKey(
                        name: "FK_UserVisitsCV_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserVisitsCV_CVs_CVId",
                        column: x => x.CVId,
                        principalTable: "CVs",
                        principalColumn: "CVId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2a8857fd-cb57-40c0-ac5e-52308f2fc7e6", "AQAAAAIAAYagAAAAEMF3ioXEO3350mpx6oXYz7kCOlafS2elOlao2/z8Sid3jmVfZT+S88nf07VplWHCBg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "ab2b5950-ac17-4233-8fb5-795485238ce5", "AQAAAAIAAYagAAAAEOLCrBQsX7bd7fLihwhV3lFuWKWWsIYgB9rCj8RLeGnFbCjiSCvYaRSRPyAuP0aWvQ==" });

            migrationBuilder.CreateIndex(
                name: "IX_UserVisitsCV_CVId",
                table: "UserVisitsCV",
                column: "CVId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserVisitsCV");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "5572f9f8-e24c-4f3a-9e0e-0ced50747f8c", "AQAAAAIAAYagAAAAEFw1+qE24t7Um5i3barWU+A+w67+vPJYm2L9M9VCas8mb55pzEBGYkf/YWuJhXkrfQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "db6ebf6f-8883-4a54-ab6e-1793c1c0fe0f", "AQAAAAIAAYagAAAAEHflqmE/gsNqWRhvLaszWgcusSLPHCUN+258erbLroODLtYgzfIAonojFdc5cB+GbQ==" });
        }
    }
}
