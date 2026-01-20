using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class tillagdDataFörUserProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "UserProjects",
                columns: new[] { "ProjectId", "UserId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserProjects",
                keyColumns: new[] { "ProjectId", "UserId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "UserProjects",
                keyColumns: new[] { "ProjectId", "UserId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "d1efe923-0f2d-4199-9382-e5ef62526531", "AQAAAAIAAYagAAAAEPf+qClC8cKSaaQ1HvyodSgeJNtqlEEqSRPecQa0DRmcrwT8IHlJJ0ocYYeKptN8jw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "ea6719ac-86d3-4b6a-90f4-c254d0af45ae", "AQAAAAIAAYagAAAAEMr+V1OvKBHc1tyQ9x6X/HyVsMPxzI3neSAZ0aSRVmIkdeCKMxhzJGnV5LopWmFn4A==" });
        }
    }
}
