using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace library_management_system.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "books",
                columns: new[] { "Id", "Author", "Description", "Genre", "Name", "Pages", "rentedby" },
                values: new object[,]
                {
                    { 1, "Johnny", "A thrilling detective story featuring the famous Sherlock Holmes.", "Action", "Sherlock Holmes", 1000, null },
                    { 2, "Johnny", "A thrilling detective story featuring the famous Sherlock Holmes.", "Action", "Sherlock Holmes", 1000, null },
                    { 3, "Johnny", "A thrilling detective story featuring the famous Sherlock Holmes.", "Action", "Sherlock Holmes", 1000, null },
                    { 4, "Johnny", "A thrilling detective story featuring the famous Sherlock Holmes.", "Action", "Sherlock Holmes", 1000, null }
                });

            migrationBuilder.InsertData(
                table: "members",
                columns: new[] { "Id", "Email", "Name", "PasswordHash", "PhoneNumber", "Role" },
                values: new object[,]
                {
                    { 1, "yishak.110402@gmail.com", "Yishak Hailu", "admin123", "0956023021", "Admin" },
                    { 2, "johnny@gmail.com", "Yohannes Hailu", "member123", "0906744603", "Member" },
                    { 3, "tsinat@gmail.com", "Tsinat Getahun", "member123", "0977452590", "Member" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "members",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "members",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "members",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
