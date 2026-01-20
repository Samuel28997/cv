using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class nullableSender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "73f75e11-1870-44f5-a0f2-d643df32cc16", "AQAAAAIAAYagAAAAEImbCVYqKeMci89j325hR5nvKgfCQRhfhWzKyBMBN264tFWS8Doiaw2xWkL8SW+i0w==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "0af0c647-d9fc-4c52-9362-37f82606f023", "AQAAAAIAAYagAAAAELQW1CzbdJ+mgJfEbn+oib6AdJ9Z14uTvd/c8uOf6qMfMkDlH8X5MVOwBAYX4mxERg==" });
        }
    }
}
