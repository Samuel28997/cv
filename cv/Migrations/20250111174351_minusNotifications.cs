using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class minusNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "9668b287-66d5-47bb-9f13-b530e4f03785", "AQAAAAIAAYagAAAAEPPSXPC3azsjI+1Xi6mskxESt+dYxBbD9WhvPjlX0ZITJRxH3d21O3eyn9GsMr0Ljw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "4da239fa-25dc-4ff2-a29f-37e193504c97", "AQAAAAIAAYagAAAAEKVa9/3azPlD73xj5nxyeuxgPcBekaOfkbQfNBTb5upryb5dxxu1dKg7KzdyRCXq8g==" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");
        }
    }
}
