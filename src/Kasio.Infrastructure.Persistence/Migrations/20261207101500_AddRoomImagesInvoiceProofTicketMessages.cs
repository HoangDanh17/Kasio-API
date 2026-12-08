using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomImagesInvoiceProofTicketMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Images",
                table: "Rooms",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "PaymentProofUrl",
                table: "Invoices",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TicketMessages",
                columns: table => new
                {
                    TicketMessageID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketID = table.Column<Guid>(type: "uuid", nullable: false),
                    SenderUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    Body = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketMessages", x => x.TicketMessageID);
                    table.ForeignKey(
                        name: "FK_TicketMessages_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketMessages_Tickets_TicketID",
                        column: x => x.TicketID,
                        principalTable: "Tickets",
                        principalColumn: "TicketID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TicketMessages_Users_SenderUserID",
                        column: x => x.SenderUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SenderUserID",
                table: "TicketMessages",
                column: "SenderUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TenantID",
                table: "TicketMessages",
                column: "TenantID");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TicketID_CreatedAt",
                table: "TicketMessages",
                columns: new[] { "TicketID", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketMessages");

            migrationBuilder.DropColumn(
                name: "Images",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "PaymentProofUrl",
                table: "Invoices");
        }
    }
}
