using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class projectmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Projects",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "e45f3d23-32d2-4ef4-b929-9347fe6ae640", "AQAAAAIAAYagAAAAEEO0KUC2ujC5BedPveqSf1cYtzo327jH9QDA5B89g8SeCyfBRhr7rCYm89wedNxpBw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "d00a43db-f386-40e2-8417-276df81ff7e4", "AQAAAAIAAYagAAAAEBW5/H/3rRe3ASFZ1dn4ZrDhR6ywo09bsCBr7n80XIyzJV1gYUZ/X1NahYmtMvpnbg==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Projects",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "50d7b46f-6512-4a62-bd77-1c5b94ca0352", "AQAAAAIAAYagAAAAEMO5eLQ9S7z+b4Nr5z1tjUQAncs0W2o965r816KfX6SeJwJYYyDhS5zaoscJcMEBiQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "49a9b8df-f92f-4cfb-943d-0d8a53aeae33", "AQAAAAIAAYagAAAAEK++7EHWQDSxyl69fR4l9wgM0jiNgj+Bi3Zcp4xfgClXQK/7Nzbd8nmTnbM79DxFmQ==" });
        }
    }
}
