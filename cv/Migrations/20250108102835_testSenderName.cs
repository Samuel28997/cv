using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class testSenderName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SenderName",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SenderName",
                table: "Messages");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "129e5cc7-6214-48c5-b417-49323dddb7c5", "AQAAAAIAAYagAAAAECwcBAHdM4TXokCB2Y9F/h7QMXc/fP3dh8Sq/AZOFKGJFKc5ImmvxZBW90txyxxbXQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "6ca74e03-8901-40ae-a8a8-7179d808d70c", "AQAAAAIAAYagAAAAEKfXuPMlZYXdmsF9fyfvGSBi4pFUc71WVeigqWkBPfj19DNrU4MT431wWGOeguy53w==" });
        }
    }
}
