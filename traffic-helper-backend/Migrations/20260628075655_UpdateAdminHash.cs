using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace traffic_helper_backend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$avL64RPaI4HGg2/xzX/pZeVsAxXCsgwN.Mm7BObMmYq/LMeQKDRf.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$KpkBkBOCkgKZJPz6MQxqFuVfGbKfk5FZqNOvVMnmWOCCRJmznNMxu");
        }
    }
}
