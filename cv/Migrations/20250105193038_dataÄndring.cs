using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class dataÄndring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "71a7fbad-28df-428a-a6be-baf824e4ab5e", "AQAAAAIAAYagAAAAEPsQTPdZBh7l/JwRY0+oKUbAoW7PGtNeLVNreDeNuhfV8R/675jl/JY4m9HAX8EEdQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "54273696-9448-4345-97d9-605cd881cf42", "AQAAAAIAAYagAAAAEIhaJwmtd8q+DQUM3BFWFl4bGzlUJ7MHC0OQwm0bGgBfhl8bUGlDxetmKsIokXGrGg==" });

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 2,
                column: "Skills",
                value: "C#, SQL, ASP.NET Core, JavaScript");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 2,
                column: "Skills",
                value: "C#, SQL, ASP.NET Core, JavaScript.");
        }
    }
}
