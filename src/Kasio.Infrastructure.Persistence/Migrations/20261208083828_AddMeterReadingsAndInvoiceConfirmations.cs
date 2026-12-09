using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMeterReadingsAndInvoiceConfirmations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MeterReadingID",
                table: "Invoices",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UnconfirmedInvoice",
                table: "Invoices",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "UnconfirmedReading",
                table: "Invoices",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "MeterReadings",
                columns: table => new
                {
                    MeterReadingID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    PeriodYear = table.Column<int>(type: "integer", nullable: false),
                    PeriodMonth = table.Column<int>(type: "integer", nullable: false),
                    ElectricityPreviousReading = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    ElectricityCurrentReading = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    WaterPreviousReading = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    WaterCurrentReading = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    ElectricityUnitPrice = table.Column<long>(type: "bigint", nullable: false),
                    WaterUnitPrice = table.Column<long>(type: "bigint", nullable: false),
                    ElectricityPhotoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    WaterPhotoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MeterReplaced = table.Column<bool>(type: "boolean", nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Draft"),
                    CreatedByUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisputedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisputeReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OwnerResponse = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OwnerRespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeterReadings", x => x.MeterReadingID);
                    table.ForeignKey(
                        name: "FK_MeterReadings_Leases_LeaseID",
                        column: x => x.LeaseID,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeterReadings_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeterReadings_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeterReadings_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_MeterReadingID",
                table: "Invoices",
                column: "MeterReadingID",
                unique: true,
                filter: "\"MeterReadingID\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadings_CreatedByUserID",
                table: "MeterReadings",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadings_LeaseID_PeriodYear_PeriodMonth",
                table: "MeterReadings",
                columns: new[] { "LeaseID", "PeriodYear", "PeriodMonth" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadings_RoomID",
                table: "MeterReadings",
                column: "RoomID");

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadings_TenantID_PeriodYear_PeriodMonth",
                table: "MeterReadings",
                columns: new[] { "TenantID", "PeriodYear", "PeriodMonth" });

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_MeterReadings_MeterReadingID",
                table: "Invoices",
                column: "MeterReadingID",
                principalTable: "MeterReadings",
                principalColumn: "MeterReadingID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_MeterReadings_MeterReadingID",
                table: "Invoices");

            migrationBuilder.DropTable(
                name: "MeterReadings");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_MeterReadingID",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "MeterReadingID",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "UnconfirmedInvoice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "UnconfirmedReading",
                table: "Invoices");
        }
    }
}
