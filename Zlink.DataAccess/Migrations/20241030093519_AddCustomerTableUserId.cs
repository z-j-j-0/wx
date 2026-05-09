using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zlink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerTableUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "CustomerTables",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTables_UserId",
                table: "CustomerTables",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerTables_FrameworkUsers_UserId",
                table: "CustomerTables",
                column: "UserId",
                principalTable: "FrameworkUsers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerTables_FrameworkUsers_UserId",
                table: "CustomerTables");

            migrationBuilder.DropIndex(
                name: "IX_CustomerTables_UserId",
                table: "CustomerTables");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CustomerTables");
        }
    }
}
