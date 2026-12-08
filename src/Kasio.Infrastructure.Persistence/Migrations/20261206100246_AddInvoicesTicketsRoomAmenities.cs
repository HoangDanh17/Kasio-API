using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoicesTicketsRoomAmenities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    InvoiceID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RenterFullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PeriodYear = table.Column<int>(type: "integer", nullable: false),
                    PeriodMonth = table.Column<int>(type: "integer", nullable: false),
                    RoomRent = table.Column<long>(type: "bigint", nullable: false),
                    Electricity = table.Column<long>(type: "bigint", nullable: false),
                    Water = table.Column<long>(type: "bigint", nullable: false),
                    ServiceFee = table.Column<long>(type: "bigint", nullable: false),
                    OtherFee = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false, defaultValue: "PendingRenterConfirmation"),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    PaidAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.InvoiceID);
                    table.ForeignKey(
                        name: "FK_Invoices_Leases_LeaseID",
                        column: x => x.LeaseID,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseID = table.Column<Guid>(type: "uuid", nullable: false),
                    RequesterUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Priority = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Normal"),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Open"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketID);
                    table.ForeignKey(
                        name: "FK_Tickets_Leases_LeaseID",
                        column: x => x.LeaseID,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_RequesterUserID",
                        column: x => x.RequesterUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_LeaseID_PeriodYear_PeriodMonth",
                table: "Invoices",
                columns: new[] { "LeaseID", "PeriodYear", "PeriodMonth" },
                unique: true,
                filter: "\"Status\" <> 'Void'");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_RoomID",
                table: "Invoices",
                column: "RoomID");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_TenantID_PeriodYear_PeriodMonth",
                table: "Invoices",
                columns: new[] { "TenantID", "PeriodYear", "PeriodMonth" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_LeaseID",
                table: "Tickets",
                column: "LeaseID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_RequesterUserID_CreatedAt",
                table: "Tickets",
                columns: new[] { "RequesterUserID", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_RoomID",
                table: "Tickets",
                column: "RoomID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TenantID_Status_CreatedAt",
                table: "Tickets",
                columns: new[] { "TenantID", "Status", "CreatedAt" });

            // Amenities của Room đổi từ mảng chuỗi sang mảng {name, quantity}.
            migrationBuilder.Sql(
                """
                UPDATE "Rooms"
                SET "Amenities" = COALESCE((
                    SELECT jsonb_agg(jsonb_build_object('name', item, 'quantity', 1))
                    FROM jsonb_array_elements_text("Rooms"."Amenities") AS item
                ), '[]'::jsonb)
                WHERE jsonb_typeof("Amenities") = 'array'
                  AND (jsonb_array_length("Amenities") = 0
                       OR jsonb_typeof("Amenities" -> 0) = 'string');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "Rooms"
                SET "Amenities" = COALESCE((
                    SELECT jsonb_agg(item ->> 'name')
                    FROM jsonb_array_elements("Rooms"."Amenities") AS item
                ), '[]'::jsonb)
                WHERE jsonb_typeof("Amenities") = 'array'
                  AND jsonb_array_length("Amenities") > 0
                  AND jsonb_typeof("Amenities" -> 0) = 'object';
                """);

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Tickets");
        }
    }
}
