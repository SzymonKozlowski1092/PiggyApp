using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailChangeVerificationCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TargetEmail",
                schema: "identity",
                table: "VerificationCodes",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.InsertData(
                schema: "identity",
                table: "VerificationCodeTypes",
                columns: new[] { "Id", "MaxAttempts", "Name" },
                values: new object[] { 3, 3, "EmailChange" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "VerificationCodeTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "TargetEmail",
                schema: "identity",
                table: "VerificationCodes");
        }
    }
}
