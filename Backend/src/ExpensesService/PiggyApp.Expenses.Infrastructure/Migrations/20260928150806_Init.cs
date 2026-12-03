using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PiggyApp.Expenses.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema("expenses");

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OriginalCurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    ThreadCurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    OriginalCurrencyPrecision = table.Column<int>(type: "int", nullable: false),
                    ThreadCurrencyPrecision = table.Column<int>(type: "int", nullable: false),
                    FxRateOriginalToThread = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    TotalOriginalCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    TotalThreadCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    ExpenseDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedByThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.CheckConstraint("CK_Expenses_DeletedAt", "[DeletedAt] IS NULL OR [DeletedAt] >= [CreatedAt]");
                    table.CheckConstraint("CK_Expenses_FxRate_Positive", "[FxRateOriginalToThread] > 0");
                    table.CheckConstraint("CK_Expenses_OriginalCurrencyPrecision", "[OriginalCurrencyPrecision] BETWEEN 0 AND 4");
                    table.CheckConstraint("CK_Expenses_SameCurrencyPrecision", "[OriginalCurrencyCode] <> [ThreadCurrencyCode] OR [OriginalCurrencyPrecision] = [ThreadCurrencyPrecision]");
                    table.CheckConstraint("CK_Expenses_SameCurrencyRate", "[OriginalCurrencyCode] <> [ThreadCurrencyCode] OR ([FxRateOriginalToThread] = 1 AND [TotalOriginalCurrency] = [TotalThreadCurrency])");
                    table.CheckConstraint("CK_Expenses_ThreadCurrencyPrecision", "[ThreadCurrencyPrecision] BETWEEN 0 AND 4");
                    table.CheckConstraint("CK_Expenses_TotalOriginal_NonNegative", "[TotalOriginalCurrency] >= 0");
                    table.CheckConstraint("CK_Expenses_TotalThread_NonNegative", "[TotalThreadCurrency] >= 0");
                    table.CheckConstraint("CK_Expenses_UpdatedAt", "[UpdatedAt] >= [CreatedAt]");
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "ExpensesEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpensesEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "Settlements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadCurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    FromThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ToThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordedByThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmountThreadCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settlements", x => x.Id);
                    table.CheckConstraint("CK_Settlements_Amount", "[AmountThreadCurrency] > 0");
                    table.CheckConstraint("CK_Settlements_DeletedAt", "[DeletedAt] IS NULL OR [DeletedAt] >= [CreatedAt]");
                    table.CheckConstraint("CK_Settlements_DifferentMembers", "[FromThreadMemberId] <> [ToThreadMemberId]");
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "SplitMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SplitMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "ExpensePayers",
                columns: table => new
                {
                    ExpenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmountPaidOriginalCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    AmountPaidThreadCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpensePayers", x => new { x.ExpenseId, x.ThreadMemberId });
                    table.CheckConstraint("CK_ExpensePayers_OriginalAmount", "[AmountPaidOriginalCurrency] > 0");
                    table.CheckConstraint("CK_ExpensePayers_ThreadAmount", "[AmountPaidThreadCurrency] >= 0");
                    table.ForeignKey(
                        name: "FK_ExpensePayers_Expenses_ExpenseId",
                        column: x => x.ExpenseId,
                        principalSchema: "expenses",
                        principalTable: "Expenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "ExpenseItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnitCostOriginalCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    LineTotalOriginalCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    LineTotalThreadCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    SplitMethodId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseItems", x => x.Id);
                    table.CheckConstraint("CK_ExpenseItems_LineTotalOriginal", "[LineTotalOriginalCurrency] > 0");
                    table.CheckConstraint("CK_ExpenseItems_LineTotalThread", "[LineTotalThreadCurrency] > 0");
                    table.CheckConstraint("CK_ExpenseItems_Position", "[Position] >= 0");
                    table.CheckConstraint("CK_ExpenseItems_Quantity", "[Quantity] > 0");
                    table.CheckConstraint("CK_ExpenseItems_UnitCost", "[UnitCostOriginalCurrency] > 0");
                    table.ForeignKey(
                        name: "FK_ExpenseItems_Expenses_ExpenseId",
                        column: x => x.ExpenseId,
                        principalSchema: "expenses",
                        principalTable: "Expenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpenseItems_SplitMethod_SplitMethodId",
                        column: x => x.SplitMethodId,
                        principalSchema: "expenses",
                        principalTable: "SplitMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                schema: "expenses",
                name: "ExpenseItemAllocations",
                columns: table => new
                {
                    ExpenseItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SplitWeight = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    AmountOwedOriginalCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    AmountOwedThreadCurrency = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseItemAllocations", x => new { x.ExpenseItemId, x.ThreadMemberId });
                    table.CheckConstraint("CK_ExpenseItemAllocations_OriginalAmount", "[AmountOwedOriginalCurrency] > 0");
                    table.CheckConstraint("CK_ExpenseItemAllocations_SplitWeight", "[SplitWeight] > 0");
                    table.CheckConstraint("CK_ExpenseItemAllocations_ThreadAmount", "[AmountOwedThreadCurrency] > 0");
                    table.ForeignKey(
                        name: "FK_ExpenseItemAllocations_ExpenseItems_ExpenseItemId",
                        column: x => x.ExpenseItemId,
                        principalSchema: "expenses",
                        principalTable: "ExpenseItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "expenses",
                table: "SplitMethod",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, true, "Equal" },
                    { 2, false, "Percentage" },
                    { 3, false, "Weighted" },
                    { 4, false, "Exact" }
                });

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpenseItemAllocations_ThreadMemberId",
                table: "ExpenseItemAllocations",
                column: "ThreadMemberId");

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpenseItems_ExpenseId_Position",
                table: "ExpenseItems",
                columns: new[] { "ExpenseId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpenseItems_SplitMethodId",
                table: "ExpenseItems",
                column: "SplitMethodId");

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpensePayers_ThreadMemberId",
                table: "ExpensePayers",
                column: "ThreadMemberId");

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_Expenses_ThreadId_ExpenseDate",
                table: "Expenses",
                columns: new[] { "ThreadId", "ExpenseDate" });

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpensesEvents_Code",
                table: "ExpensesEvents",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_ExpensesEvents_Name",
                table: "ExpensesEvents",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_Settlements_ThreadId_CreatedAt",
                table: "Settlements",
                columns: new[] { "ThreadId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_Settlements_ThreadId_FromThreadMemberId",
                table: "Settlements",
                columns: new[] { "ThreadId", "FromThreadMemberId" });

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_Settlements_ThreadId_ToThreadMemberId",
                table: "Settlements",
                columns: new[] { "ThreadId", "ToThreadMemberId" });

            migrationBuilder.CreateIndex(
                schema: "expenses",
                name: "IX_SplitMethod_Name",
                table: "SplitMethod",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                schema: "expenses",
                name: "ExpenseItemAllocations");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "ExpensePayers");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "ExpensesEvents");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "Settlements");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "ExpenseItems");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "Expenses");

            migrationBuilder.DropTable(
                schema: "expenses",
                name: "SplitMethod");
        }
    }
}
