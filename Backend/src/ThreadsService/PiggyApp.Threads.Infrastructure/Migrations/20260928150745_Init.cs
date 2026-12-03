using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PiggyApp.Threads.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema("threads");

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "ThreadMemberRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThreadMemberRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "ThreadTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InviteCodeMaxUses = table.Column<int>(type: "int", nullable: false),
                    InviteCodeLifetimeMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThreadTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "Threads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    ThreadTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Threads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Threads_ThreadTypes_ThreadTypeId",
                        column: x => x.ThreadTypeId,
                        principalSchema: "threads",
                        principalTable: "ThreadTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "ContactThreads",
                columns: table => new
                {
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfilePairKey = table.Column<string>(type: "nvarchar(65)", maxLength: 65, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactThreads", x => x.ThreadId);
                    table.ForeignKey(
                        name: "FK_ContactThreads_Threads_ThreadId",
                        column: x => x.ThreadId,
                        principalSchema: "threads",
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "GroupThreads",
                columns: table => new
                {
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupThreads", x => x.ThreadId);
                    table.ForeignKey(
                        name: "FK_GroupThreads_Threads_ThreadId",
                        column: x => x.ThreadId,
                        principalSchema: "threads",
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "InviteCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    UsesCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MaxUses = table.Column<int>(type: "int", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedByProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    ThreadTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InviteCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InviteCodes_ThreadTypes_ThreadTypeId",
                        column: x => x.ThreadTypeId,
                        principalSchema: "threads",
                        principalTable: "ThreadTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InviteCodes_Threads_ThreadId",
                        column: x => x.ThreadId,
                        principalSchema: "threads",
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                schema: "threads",
                name: "ThreadMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    JoinedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LeftAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThreadMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThreadMembers_ThreadMemberRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "threads",
                        principalTable: "ThreadMemberRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThreadMembers_Threads_ThreadId",
                        column: x => x.ThreadId,
                        principalSchema: "threads",
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "threads",
                table: "ThreadMemberRoles",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "OWNER", "Owner" },
                    { 2, "ADMIN", "Admin" },
                    { 3, "MEMBER", "Member" }
                });

            migrationBuilder.InsertData(
                schema: "threads",
                table: "ThreadTypes",
                columns: new[] { "Id", "Code", "InviteCodeLifetimeMinutes", "InviteCodeMaxUses", "Name" },
                values: new object[,]
                {
                    { 1, "GROUP", 15, 25, "Group" },
                    { 2, "CONTACT", 15, 1, "Contact" }
                });

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ContactThreads_ProfilePairKey",
                table: "ContactThreads",
                column: "ProfilePairKey",
                unique: true,
                filter: "[ProfilePairKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_InviteCodes_Code",
                table: "InviteCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_InviteCodes_ThreadId",
                table: "InviteCodes",
                column: "ThreadId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_InviteCodes_ThreadTypeId",
                table: "InviteCodes",
                column: "ThreadTypeId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMemberRoles_Code",
                table: "ThreadMemberRoles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMemberRoles_Name",
                table: "ThreadMemberRoles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMembers_ProfileId",
                table: "ThreadMembers",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMembers_ProfileId_ThreadId",
                table: "ThreadMembers",
                columns: new[] { "ProfileId", "ThreadId" },
                unique: true,
                filter: "[ProfileId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMembers_RoleId",
                table: "ThreadMembers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadMembers_ThreadId",
                table: "ThreadMembers",
                column: "ThreadId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_Threads_ThreadTypeId",
                table: "Threads",
                column: "ThreadTypeId");

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadTypes_Code",
                table: "ThreadTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                schema: "threads",
                name: "IX_ThreadTypes_Name",
                table: "ThreadTypes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                schema: "threads",
                name: "ContactThreads");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "GroupThreads");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "InviteCodes");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "ThreadMembers");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "ThreadMemberRoles");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "Threads");

            migrationBuilder.DropTable(
                schema: "threads",
                name: "ThreadTypes");
        }
    }
}
