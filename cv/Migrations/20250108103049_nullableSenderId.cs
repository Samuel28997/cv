using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class nullableSenderId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SenderId",
                table: "Messages",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SenderId",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "d4e16c0a-1491-4102-b091-0acb202ed166", "AQAAAAIAAYagAAAAEGcSG82ILpO6JJJeBb+Mx8byK/f/MYKov2rKcbfMKvwfk95+ivK3w34pX0RmoRT2Lg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "51428aee-ff20-4e82-9dff-90ad122f3dd9", "AQAAAAIAAYagAAAAEJtXqwp491iqk8PzxzIaJDvbJx4rHHa1PUKsVG1r4OmR/JAeF4yafvvKE6FQSPQGwg==" });
        }
    }
}
