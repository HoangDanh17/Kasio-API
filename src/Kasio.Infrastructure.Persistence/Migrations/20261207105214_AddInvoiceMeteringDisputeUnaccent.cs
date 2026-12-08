using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceMeteringDisputeUnaccent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS unaccent;", suppressTransaction: true);

            migrationBuilder.AddColumn<string>(
                name: "DisputeReason",
                table: "Invoices",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ElectricityUnitPrice",
                table: "Invoices",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "ElectricityUsage",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<long>(
                name: "WaterUnitPrice",
                table: "Invoices",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "WaterUsage",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisputeReason",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ElectricityUnitPrice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ElectricityUsage",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "WaterUnitPrice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "WaterUsage",
                table: "Invoices");
        }
    }
}
