using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PiggyApp.Expenses.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AllowZeroExpenseTotalsAndConvertedPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_TotalOriginal_Positive",
                table: "Expenses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_TotalThread_Positive",
                table: "Expenses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ExpensePayers_ThreadAmount",
                table: "ExpensePayers");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_TotalOriginal_NonNegative",
                table: "Expenses",
                sql: "[TotalOriginalCurrency] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_TotalThread_NonNegative",
                table: "Expenses",
                sql: "[TotalThreadCurrency] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ExpensePayers_ThreadAmount",
                table: "ExpensePayers",
                sql: "[AmountPaidThreadCurrency] >= 0");

            migrationBuilder.InsertData(
                table: "SplitMethod",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, true, "Equal" },
                    { 2, false, "Percentage" },
                    { 3, false, "Weighted" },
                    { 4, false, "Exact" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SplitMethod",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SplitMethod",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SplitMethod",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SplitMethod",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_TotalOriginal_NonNegative",
                table: "Expenses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Expenses_TotalThread_NonNegative",
                table: "Expenses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ExpensePayers_ThreadAmount",
                table: "ExpensePayers");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_TotalOriginal_Positive",
                table: "Expenses",
                sql: "[TotalOriginalCurrency] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Expenses_TotalThread_Positive",
                table: "Expenses",
                sql: "[TotalThreadCurrency] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ExpensePayers_ThreadAmount",
                table: "ExpensePayers",
                sql: "[AmountPaidThreadCurrency] > 0");
        }
    }
}
