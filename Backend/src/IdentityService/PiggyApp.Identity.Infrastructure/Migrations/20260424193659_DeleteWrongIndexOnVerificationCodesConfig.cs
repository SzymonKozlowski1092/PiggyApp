using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteWrongIndexOnVerificationCodesConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VerificationCodes_UserId_TypeId",
                table: "VerificationCodes");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCodes_UserId",
                table: "VerificationCodes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VerificationCodes_UserId",
                table: "VerificationCodes");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCodes_UserId_TypeId",
                table: "VerificationCodes",
                columns: new[] { "UserId", "TypeId" },
                unique: true);
        }
    }
}
