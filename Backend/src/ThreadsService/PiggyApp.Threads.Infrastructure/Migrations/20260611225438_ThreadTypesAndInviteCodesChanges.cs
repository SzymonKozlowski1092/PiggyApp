using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PiggyApp.Threads.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ThreadTypesAndInviteCodesChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InviteCodeLifetimeMinutes",
                table: "ThreadTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedAt",
                table: "ThreadMembers",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxUses",
                table: "InviteCodes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InviteCodeLifetimeMinutes",
                table: "ThreadTypes");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ThreadMembers");

            migrationBuilder.DropColumn(
                name: "MaxUses",
                table: "InviteCodes");
        }
    }
}
