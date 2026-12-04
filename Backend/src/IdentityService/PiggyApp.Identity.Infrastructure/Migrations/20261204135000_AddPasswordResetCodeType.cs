using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordResetCodeType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "VerificationCodeTypes",
                columns: new[] { "Id", "MaxAttempts", "Name" },
                values: new object[] { 2, 3, "PasswordReset" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "VerificationCodeTypes",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
