using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceReadingsAndResponses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DisputeRespondedAt",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ElectricityCurrentReading",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ElectricityPreviousReading",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "OwnerDisputeResponse",
                table: "Invoices",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WaterCurrentReading",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WaterPreviousReading",
                table: "Invoices",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisputeRespondedAt",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ElectricityCurrentReading",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ElectricityPreviousReading",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "OwnerDisputeResponse",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "WaterCurrentReading",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "WaterPreviousReading",
                table: "Invoices");
        }
    }
}
