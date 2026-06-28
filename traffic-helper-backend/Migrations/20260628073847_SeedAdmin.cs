using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace traffic_helper_backend.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, "Administrator", "$2a$11$KpkBkBOCkgKZJPz6MQxqFuVfGbKfk5FZqNOvVMnmWOCCRJmznNMxu", "admin", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
