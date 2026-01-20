using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class dataAnnotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "e6f4b6c8-38a7-473c-96f4-c87b7dc4ea41", "AQAAAAIAAYagAAAAEAiLF1vjLDs1MqbL5JeQxaflcPKFq2EL1w2302XWNFimfj4FkYooHwR+0ugDyv6PxA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2f6c845a-8735-4cc0-a9a2-2005548f46b9", "AQAAAAIAAYagAAAAEAjlmQxWAMrK33dRlAMOFdDL4qNUEnnaRsVQ0KGSITeablE0xHvs2mLwoHhEyhf/Cw==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
