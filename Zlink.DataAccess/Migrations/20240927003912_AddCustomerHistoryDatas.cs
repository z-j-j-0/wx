using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zlink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerHistoryDatas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "CustomerTables");

            migrationBuilder.DropColumn(
                name: "Company",
                table: "CustomerTables");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "CustomerTables");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "CustomerTables",
                newName: "Department");

            migrationBuilder.RenameColumn(
                name: "CompanyPhone",
                table: "CustomerTables",
                newName: "Position");

            migrationBuilder.AddColumn<Guid>(
                name: "Actual_UserId",
                table: "VisitsTables",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<DateTime>(
                name: "Actual_VisitDate",
                table: "VisitsTables",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedBack",
                table: "VisitsTables",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "Next_Visit",
                table: "VisitsTables",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Visit_Theme",
                table: "VisitsTables",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Types",
                table: "IndustryOpportunitys",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "IndustryOpportunitys",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<Guid>(
                name: "Actual_UserId",
                table: "IndustryOpportunitys",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyInfoId",
                table: "IndustryOpportunitys",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "IndustryOpportunitys",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Members",
                table: "IndustryOpportunitys",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "IndustryOpportunitys",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "IndustryOpportunitys",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "IndustryOpportunitys",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<string>(
                name: "Effect",
                table: "IndustryOpportunityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FeedBack",
                table: "IndustryOpportunityLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RecordTheme",
                table: "IndustryOpportunityLogs",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "RecordTime",
                table: "IndustryOpportunityLogs",
                type: "datetime(6)",
                maxLength: 100,
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "IndustryOpportunityLogs",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyInfoId",
                table: "CustomerTables",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<string>(
                name: "Customer_level",
                table: "CustomerTables",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CompanyInfos",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreateBy = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UpdateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UpdateBy = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyInfos", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CustomerHistoryDatas",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CustomerTableId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    DataType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    JsonData = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NewJsonData = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreateBy = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UpdateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UpdateBy = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerHistoryDatas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CustomerHistoryDatas_CustomerTables_CustomerTableId",
                        column: x => x.CustomerTableId,
                        principalTable: "CustomerTables",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_VisitsTables_Actual_UserId",
                table: "VisitsTables",
                column: "Actual_UserId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryOpportunitys_Actual_UserId",
                table: "IndustryOpportunitys",
                column: "Actual_UserId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryOpportunitys_CompanyInfoId",
                table: "IndustryOpportunitys",
                column: "CompanyInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryOpportunitys_UserId",
                table: "IndustryOpportunitys",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryOpportunityLogs_UserId",
                table: "IndustryOpportunityLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTables_CompanyInfoId",
                table: "CustomerTables",
                column: "CompanyInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerHistoryDatas_CustomerTableId",
                table: "CustomerHistoryDatas",
                column: "CustomerTableId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerTables_CompanyInfos_CompanyInfoId",
                table: "CustomerTables",
                column: "CompanyInfoId",
                principalTable: "CompanyInfos",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IndustryOpportunityLogs_FrameworkUsers_UserId",
                table: "IndustryOpportunityLogs",
                column: "UserId",
                principalTable: "FrameworkUsers",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IndustryOpportunitys_CompanyInfos_CompanyInfoId",
                table: "IndustryOpportunitys",
                column: "CompanyInfoId",
                principalTable: "CompanyInfos",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_IndustryOpportunitys_FrameworkUsers_Actual_UserId",
                table: "IndustryOpportunitys",
                column: "Actual_UserId",
                principalTable: "FrameworkUsers",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_IndustryOpportunitys_FrameworkUsers_UserId",
                table: "IndustryOpportunitys",
                column: "UserId",
                principalTable: "FrameworkUsers",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_VisitsTables_FrameworkUsers_Actual_UserId",
                table: "VisitsTables",
                column: "Actual_UserId",
                principalTable: "FrameworkUsers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerTables_CompanyInfos_CompanyInfoId",
                table: "CustomerTables");

            migrationBuilder.DropForeignKey(
                name: "FK_IndustryOpportunityLogs_FrameworkUsers_UserId",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_IndustryOpportunitys_CompanyInfos_CompanyInfoId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropForeignKey(
                name: "FK_IndustryOpportunitys_FrameworkUsers_Actual_UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropForeignKey(
                name: "FK_IndustryOpportunitys_FrameworkUsers_UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropForeignKey(
                name: "FK_VisitsTables_FrameworkUsers_Actual_UserId",
                table: "VisitsTables");

            migrationBuilder.DropTable(
                name: "CompanyInfos");

            migrationBuilder.DropTable(
                name: "CustomerHistoryDatas");

            migrationBuilder.DropIndex(
                name: "IX_VisitsTables_Actual_UserId",
                table: "VisitsTables");

            migrationBuilder.DropIndex(
                name: "IX_IndustryOpportunitys_Actual_UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropIndex(
                name: "IX_IndustryOpportunitys_CompanyInfoId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropIndex(
                name: "IX_IndustryOpportunitys_UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropIndex(
                name: "IX_IndustryOpportunityLogs_UserId",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropIndex(
                name: "IX_CustomerTables_CompanyInfoId",
                table: "CustomerTables");

            migrationBuilder.DropColumn(
                name: "Actual_UserId",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "Actual_VisitDate",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "FeedBack",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "Next_Visit",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "Visit_Theme",
                table: "VisitsTables");

            migrationBuilder.DropColumn(
                name: "Actual_UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "CompanyInfoId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "Members",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "IndustryOpportunitys");

            migrationBuilder.DropColumn(
                name: "Effect",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropColumn(
                name: "FeedBack",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropColumn(
                name: "RecordTheme",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropColumn(
                name: "RecordTime",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "IndustryOpportunityLogs");

            migrationBuilder.DropColumn(
                name: "CompanyInfoId",
                table: "CustomerTables");

            migrationBuilder.DropColumn(
                name: "Customer_level",
                table: "CustomerTables");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "CustomerTables",
                newName: "CompanyPhone");

            migrationBuilder.RenameColumn(
                name: "Department",
                table: "CustomerTables",
                newName: "Email");

            migrationBuilder.AlterColumn<int>(
                name: "Types",
                table: "IndustryOpportunitys",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "IndustryOpportunitys",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "CustomerTables",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "CustomerTables",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "CustomerTables",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
