using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConditionReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConditionReports",
                columns: table => new
                {
                    ConditionReportID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedByUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisputedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LockedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RenterDisputeReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    UnconfirmedCheckout = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConditionReports", x => x.ConditionReportID);
                    table.ForeignKey(
                        name: "FK_ConditionReports_Leases_LeaseID",
                        column: x => x.LeaseID,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConditionReports_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConditionReports_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConditionReports_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConditionReportItems",
                columns: table => new
                {
                    ConditionReportItemID = table.Column<Guid>(type: "uuid", nullable: false),
                    Area = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Condition = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    ConditionReportID = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConditionReportItems", x => x.ConditionReportItemID);
                    table.ForeignKey(
                        name: "FK_ConditionReportItems_ConditionReports_ConditionReportID",
                        column: x => x.ConditionReportID,
                        principalTable: "ConditionReports",
                        principalColumn: "ConditionReportID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConditionReportPhotos",
                columns: table => new
                {
                    ConditionReportPhotoID = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UploadedByUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    ConditionReportItemID = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConditionReportPhotos", x => x.ConditionReportPhotoID);
                    table.ForeignKey(
                        name: "FK_ConditionReportPhotos_ConditionReportItems_ConditionReportI~",
                        column: x => x.ConditionReportItemID,
                        principalTable: "ConditionReportItems",
                        principalColumn: "ConditionReportItemID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConditionReportPhotos_Users_UploadedByUserID",
                        column: x => x.UploadedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReportItems_ConditionReportID",
                table: "ConditionReportItems",
                column: "ConditionReportID");

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReportPhotos_ConditionReportItemID",
                table: "ConditionReportPhotos",
                column: "ConditionReportItemID");

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReportPhotos_UploadedByUserID",
                table: "ConditionReportPhotos",
                column: "UploadedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReports_CreatedByUserID",
                table: "ConditionReports",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReports_LeaseID_Type",
                table: "ConditionReports",
                columns: new[] { "LeaseID", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReports_RoomID",
                table: "ConditionReports",
                column: "RoomID");

            migrationBuilder.CreateIndex(
                name: "IX_ConditionReports_TenantID_LeaseID",
                table: "ConditionReports",
                columns: new[] { "TenantID", "LeaseID" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConditionReportPhotos");

            migrationBuilder.DropTable(
                name: "ConditionReportItems");

            migrationBuilder.DropTable(
                name: "ConditionReports");
        }
    }
}
