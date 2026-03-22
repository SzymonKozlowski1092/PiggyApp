using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdMaxUsageToVerificationCodeType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxAttempts",
                table: "VerificationCodeTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxAttempts",
                table: "VerificationCodeTypes");
        }
    }
}
