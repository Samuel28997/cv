using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class databasereset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "c31d6883-ddba-4662-85a2-4c906d42e88c", "AQAAAAIAAYagAAAAED8njNPEDythI01B77+P0fPykyv3Ar84P/wgTUJ8peRVDAUWHC9RB+7Vr0F1ig5vWg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2dd95c29-518b-4f1f-b883-282bfd08a924", "AQAAAAIAAYagAAAAENoxKimP+fNNbin1WHAVQ/2kfyqzSyLxqoQ0cwcKQXh9FnkBBPckYbT5MTz22QIhZA==" });
        }
    }
}
