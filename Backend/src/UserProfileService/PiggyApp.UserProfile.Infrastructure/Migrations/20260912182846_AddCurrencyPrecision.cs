using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.UserProfile.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrencyPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Precision",
                table: "Currencies",
                type: "int",
                nullable: true);

            // Existing custom catalog entries need an explicit precision; never assume a default.
            // EXEC also supports SQL scripts that add and populate the column in one batch.
            migrationBuilder.Sql("""
                EXEC(N'
                    UPDATE [Currencies] SET [Precision] = 2 WHERE [Code] IN (''PLN'', ''USD'', ''EUR'', ''GBP'');
                    UPDATE [Currencies] SET [Precision] = 0 WHERE [Code] = ''JPY'';
                    IF EXISTS (SELECT 1 FROM [Currencies] WHERE [Precision] IS NULL)
                        THROW 50001, ''Set explicit precision for custom currencies in this migration before applying it.'', 1;
                ');
                """);

            migrationBuilder.AlterColumn<int>(
                name: "Precision",
                table: "Currencies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Currencies_Precision",
                table: "Currencies",
                sql: "[Precision] BETWEEN 0 AND 4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Currencies_Precision",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "Precision",
                table: "Currencies");
        }
    }
}
