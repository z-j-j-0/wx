using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zlink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddisFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isFlag",
                table: "VisitsTables",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isFlag",
                table: "IndustryOpportunityLogs",
                type: "tinyint(1)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isFlag",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "isFlag",
                table: "IndustryOpportunityLogs");
        }
    }
}
