using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AppSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefaultMinStockLevel = table.Column<int>(type: "int", nullable: false),
                    DefaultSaleCurrencyId = table.Column<int>(type: "int", nullable: false),
                    RefundPeriodDays = table.Column<int>(type: "int", nullable: false),
                    ReportDefaultPeriodDays = table.Column<int>(type: "int", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CompanyAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CompanyTaxNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    ModifiedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                    table.CheckConstraint("CK_AppSettings_SingleRow", "[Id] = 1");
                    table.ForeignKey(
                        name: "FK_AppSettings_Currencies_DefaultSaleCurrencyId",
                        column: x => x.DefaultSaleCurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppSettings_Users_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Id", "CompanyAddress", "CompanyName", "CompanyTaxNumber", "CreatedAtUtc", "DefaultMinStockLevel", "DefaultSaleCurrencyId", "IsDeleted", "ModifiedAtUtc", "ModifiedByUserId", "RefundPeriodDays", "ReportDefaultPeriodDays" },
                values: new object[] { 1, "Maršala Tita 1, Sarajevo", "Zalihe d.o.o.", "4200000000002", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, 1, false, null, null, 14, 30 });

            migrationBuilder.CreateIndex(
                name: "IX_AppSettings_DefaultSaleCurrencyId",
                table: "AppSettings",
                column: "DefaultSaleCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppSettings_ModifiedByUserId",
                table: "AppSettings",
                column: "ModifiedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");
        }
    }
}
