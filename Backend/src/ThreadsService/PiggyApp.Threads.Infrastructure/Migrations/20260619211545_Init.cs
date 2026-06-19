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
            migrationBuilder.CreateTable(
                name: "GroupThreadMemberRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupThreadMemberRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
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
                        principalTable: "ThreadTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactThreads",
                columns: table => new
                {
                    ThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserHigherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserLowerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomNameForHigherUser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CustomNameForLowerUser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactThreads", x => x.ThreadId);
                    table.CheckConstraint("CK_ContactThreads_DistinctUsers", "[UserHigherId] <> [UserLowerId]");
                    table.ForeignKey(
                        name: "FK_ContactThreads_Threads_ThreadId",
                        column: x => x.ThreadId,
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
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
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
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
                    GroupThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    ThreadTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InviteCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InviteCodes_ThreadTypes_ThreadTypeId",
                        column: x => x.ThreadTypeId,
                        principalTable: "ThreadTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InviteCodes_Threads_GroupThreadId",
                        column: x => x.GroupThreadId,
                        principalTable: "Threads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroupThreadMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    JoinedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LeftAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    GroupThreadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupThreadMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupThreadMembers_GroupThreadMemberRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "GroupThreadMemberRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GroupThreadMembers_GroupThreads_GroupThreadId",
                        column: x => x.GroupThreadId,
                        principalTable: "GroupThreads",
                        principalColumn: "ThreadId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "GroupThreadMemberRoles",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "OWNER", "Owner" },
                    { 2, "ADMIN", "Admin" },
                    { 3, "MEMBER", "Member" }
                });

            migrationBuilder.InsertData(
                table: "ThreadTypes",
                columns: new[] { "Id", "Code", "InviteCodeLifetimeMinutes", "InviteCodeMaxUses", "Name" },
                values: new object[,]
                {
                    { 1, "GROUP", 15, 25, "Group" },
                    { 2, "CONTACT", 15, 1, "Contact" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactThreads_UserHigherId_UserLowerId",
                table: "ContactThreads",
                columns: new[] { "UserHigherId", "UserLowerId" },
                unique: true,
                filter: "[UserHigherId] IS NOT NULL AND [UserLowerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMemberRoles_Code",
                table: "GroupThreadMemberRoles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMemberRoles_Name",
                table: "GroupThreadMemberRoles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMembers_GroupThreadId",
                table: "GroupThreadMembers",
                column: "GroupThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMembers_ProfileId",
                table: "GroupThreadMembers",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMembers_ProfileId_GroupThreadId",
                table: "GroupThreadMembers",
                columns: new[] { "ProfileId", "GroupThreadId" },
                unique: true,
                filter: "[ProfileId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GroupThreadMembers_RoleId",
                table: "GroupThreadMembers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_InviteCodes_Code",
                table: "InviteCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InviteCodes_GroupThreadId",
                table: "InviteCodes",
                column: "GroupThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_InviteCodes_ThreadTypeId",
                table: "InviteCodes",
                column: "ThreadTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Threads_ThreadTypeId",
                table: "Threads",
                column: "ThreadTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThreadTypes_Code",
                table: "ThreadTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThreadTypes_Name",
                table: "ThreadTypes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactThreads");

            migrationBuilder.DropTable(
                name: "GroupThreadMembers");

            migrationBuilder.DropTable(
                name: "InviteCodes");

            migrationBuilder.DropTable(
                name: "GroupThreadMemberRoles");

            migrationBuilder.DropTable(
                name: "GroupThreads");

            migrationBuilder.DropTable(
                name: "Threads");

            migrationBuilder.DropTable(
                name: "ThreadTypes");
        }
    }
}
