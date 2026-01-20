using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cv.Migrations
{
    /// <inheritdoc />
    public partial class uppdateradExempelData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "ConcurrencyStamp", "Email", "FirstName", "IsPrivate", "LastName", "Password", "PasswordHash", "UserName" },
                values: new object[] { "Kungsgatan 13", "5572f9f8-e24c-4f3a-9e0e-0ced50747f8c", "sven.svensson@gmail.com", "Sven", true, "Svensson", null, "AQAAAAIAAYagAAAAEFw1+qE24t7Um5i3barWU+A+w67+vPJYm2L9M9VCas8mb55pzEBGYkf/YWuJhXkrfQ==", "sven.svensson@gmail.com" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "ConcurrencyStamp", "Email", "FirstName", "LastName", "Password", "PasswordHash", "UserName" },
                values: new object[] { "Drottinggatan 41", "db6ebf6f-8883-4a54-ab6e-1793c1c0fe0f", "isak.isaksson32@hotmail.com", "Isak", "Isaksson", null, "AQAAAAIAAYagAAAAEHflqmE/gsNqWRhvLaszWgcusSLPHCUN+258erbLroODLtYgzfIAonojFdc5cB+GbQ==", "isak.isaksson32@hotmail.com" });

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 1,
                columns: new[] { "Education", "Experience", "Skills", "Summary" },
                values: new object[] { "Kandidatexamen i datavetenskap, Stockholm Universitet, 2018", "Frontend-utvecklare på Google (2019-2023)", "HTML, CSS, JavaScript", "Driven utvecklare med fokus på frontend." });

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 2,
                columns: new[] { "Education", "Experience", "Skills", "Summary" },
                values: new object[] { "Kandidatexamen i systemvetenskap, Örebro Universitet, 2017.", "Arbetat på Samsung som utvecklare mellan 2018–2024.", "C#, SQL, ASP.NET Core, JavaScript.", "Jag är en mjukvaruutvecklare med 5 års erfarenhet." });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 1,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Bygg en applikation för att skapa och hantera CV:n.", "CV-hanterare" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 2,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Utveckling av en responsiv e-handelsplattform för små företag.", "E-handelsplattform" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "ConcurrencyStamp", "Email", "FirstName", "IsPrivate", "LastName", "Password", "PasswordHash", "UserName" },
                values: new object[] { "ADRESS 123", "131d7b38-77aa-468c-be98-d45cee29afad", "user1@email.com", "FÖRNAMN", false, "EFTERNAMN", "password1", null, "user1@email.com" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "ConcurrencyStamp", "Email", "FirstName", "LastName", "Password", "PasswordHash", "UserName" },
                values: new object[] { "2ADRESS 123", "1dcc62bd-451b-4248-9969-527cd20d6195", "user2@email.com", "2FÖRNAMN", "2EFTERNAMN", "password2", null, "user2@email.com" });

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 1,
                columns: new[] { "Education", "Experience", "Skills", "Summary" },
                values: new object[] { "UTBILDNING", "ERFARENHET", "SKICKLINGHETER", "SAMMANFATTNING" });

            migrationBuilder.UpdateData(
                table: "CVs",
                keyColumn: "CVId",
                keyValue: 2,
                columns: new[] { "Education", "Experience", "Skills", "Summary" },
                values: new object[] { "2UTBILDNING", "2ERFARENHET", "2SKICKLINGHETER", "2SAMMANFATTNING" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 1,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Description", "Titel" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 2,
                columns: new[] { "Description", "Title" },
                values: new object[] { "2Description", "2Titel" });
        }
    }
}
