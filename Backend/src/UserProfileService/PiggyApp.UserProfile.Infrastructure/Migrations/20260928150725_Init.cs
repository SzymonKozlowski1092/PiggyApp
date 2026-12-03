using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PiggyApp.UserProfile.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema("user_profile");

            migrationBuilder.CreateTable(
                schema: "user_profile",
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Precision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                    table.CheckConstraint("CK_Currencies_Precision", "[Precision] BETWEEN 0 AND 4");
                });

            migrationBuilder.CreateTable(
                schema: "user_profile",
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NativeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                schema: "user_profile",
                name: "Persons",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                schema: "user_profile",
                name: "Profiles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: true),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                schema: "user_profile",
                name: "UserPreferences",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserPreferences_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalSchema: "user_profile",
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserPreferences_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "user_profile",
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "user_profile",
                table: "Currencies",
                columns: new[] { "Id", "Code", "Name", "Precision", "Symbol" },
                values: new object[,]
                {
                    { 1, "PLN", "Polish złoty", 2, "zł" },
                    { 2, "USD", "US Dollar", 2, "$" },
                    { 3, "EUR", "Euro", 2, "€" },
                    { 4, "GBP", "British Pound", 2, "£" },
                    { 5, "JPY", "Japanese Yen", 0, "¥" }
                });

            migrationBuilder.InsertData(
                schema: "user_profile",
                table: "Languages",
                columns: new[] { "Id", "Code", "IsActive", "Name", "NativeName" },
                values: new object[] { 1, "pl", true, "Polish", "Polski" });

            migrationBuilder.CreateIndex(
                schema: "user_profile",
                name: "IX_Currencies_Code",
                table: "Currencies",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "user_profile",
                name: "IX_Languages_Code",
                table: "Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "user_profile",
                name: "IX_UserPreferences_CurrencyId",
                table: "UserPreferences",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                schema: "user_profile",
                name: "IX_UserPreferences_LanguageId",
                table: "UserPreferences",
                column: "LanguageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                schema: "user_profile",
                name: "Persons");

            migrationBuilder.DropTable(
                schema: "user_profile",
                name: "Profiles");

            migrationBuilder.DropTable(
                schema: "user_profile",
                name: "UserPreferences");

            migrationBuilder.DropTable(
                schema: "user_profile",
                name: "Currencies");

            migrationBuilder.DropTable(
                schema: "user_profile",
                name: "Languages");
        }
    }
}
