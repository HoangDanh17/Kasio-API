using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLeases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaseTemplates",
                columns: table => new
                {
                    TemplateID = table.Column<Guid>(type: "uuid", nullable: false),
                    Scope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ArchivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaseTemplates", x => x.TemplateID);
                    table.ForeignKey(
                        name: "FK_LeaseTemplates_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Leases",
                columns: table => new
                {
                    LeaseID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    RepresentativeUserID = table.Column<Guid>(type: "uuid", nullable: true),
                    RenterFullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RenterEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    RenterPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RenterAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RenterGender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RenterDob = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateVersion = table.Column<int>(type: "integer", nullable: false),
                    CurrentRevisionNo = table.Column<int>(type: "integer", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Rent = table.Column<long>(type: "bigint", nullable: false),
                    Deposit = table.Column<long>(type: "bigint", nullable: false),
                    BillingCycle = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PaymentDueDay = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    HandoverAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TerminatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TerminationReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    InvitationTokenHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    InvitationExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InvitationUsedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leases", x => x.LeaseID);
                    table.ForeignKey(
                        name: "FK_Leases_LeaseTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "LeaseTemplates",
                        principalColumn: "TemplateID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Leases_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Leases_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Leases_Users_RepresentativeUserID",
                        column: x => x.RepresentativeUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LeaseRevisions",
                columns: table => new
                {
                    LeaseRevisionID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevisionNo = table.Column<int>(type: "integer", nullable: false),
                    ChangeType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BeforeHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    AfterHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaseRevisions", x => x.LeaseRevisionID);
                    table.ForeignKey(
                        name: "FK_LeaseRevisions_Leases_LeaseId",
                        column: x => x.LeaseId,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaseVersions",
                columns: table => new
                {
                    LeaseVersionID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateVersion = table.Column<int>(type: "integer", nullable: false),
                    VersionNo = table.Column<int>(type: "integer", nullable: false),
                    ChangeType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ChangeReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ContentHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    PdfObjectKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PdfHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaseVersions", x => x.LeaseVersionID);
                    table.ForeignKey(
                        name: "FK_LeaseVersions_Leases_LeaseId",
                        column: x => x.LeaseId,
                        principalTable: "Leases",
                        principalColumn: "LeaseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaseSignatures",
                columns: table => new
                {
                    LeaseSignatureID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Ip = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Device = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ConsentVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaseSignatures", x => x.LeaseSignatureID);
                    table.ForeignKey(
                        name: "FK_LeaseSignatures_LeaseVersions_LeaseVersionId",
                        column: x => x.LeaseVersionId,
                        principalTable: "LeaseVersions",
                        principalColumn: "LeaseVersionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaseRevisions_LeaseId_RevisionNo",
                table: "LeaseRevisions",
                columns: new[] { "LeaseId", "RevisionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaseRevisions_TenantId_LeaseId",
                table: "LeaseRevisions",
                columns: new[] { "TenantId", "LeaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_Leases_InvitationTokenHash",
                table: "Leases",
                column: "InvitationTokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Leases_RenterEmail",
                table: "Leases",
                column: "RenterEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Leases_RepresentativeUserID",
                table: "Leases",
                column: "RepresentativeUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Leases_RoomID_Active",
                table: "Leases",
                column: "RoomID",
                unique: true,
                filter: "\"Status\" = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_Leases_TemplateId",
                table: "Leases",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Leases_TenantID_Status",
                table: "Leases",
                columns: new[] { "TenantID", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LeaseSignatures_LeaseVersionId",
                table: "LeaseSignatures",
                column: "LeaseVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaseSignatures_TenantId_UserId",
                table: "LeaseSignatures",
                columns: new[] { "TenantId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_LeaseTemplates_System_Code_Published",
                table: "LeaseTemplates",
                column: "Code",
                unique: true,
                filter: "\"Scope\" = 'System' AND \"Status\" = 'Published'");

            migrationBuilder.CreateIndex(
                name: "IX_LeaseTemplates_System_Code_Version",
                table: "LeaseTemplates",
                columns: new[] { "Code", "Version" },
                unique: true,
                filter: "\"Scope\" = 'System'");

            migrationBuilder.CreateIndex(
                name: "IX_LeaseTemplates_Tenant_Code_Published",
                table: "LeaseTemplates",
                columns: new[] { "TenantID", "Code" },
                unique: true,
                filter: "\"Scope\" = 'Tenant' AND \"Status\" = 'Published'");

            migrationBuilder.CreateIndex(
                name: "IX_LeaseTemplates_Tenant_Code_Version",
                table: "LeaseTemplates",
                columns: new[] { "TenantID", "Code", "Version" },
                unique: true,
                filter: "\"Scope\" = 'Tenant'");

            migrationBuilder.CreateIndex(
                name: "IX_LeaseVersions_LeaseId_VersionNo",
                table: "LeaseVersions",
                columns: new[] { "LeaseId", "VersionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaseVersions_TenantId_LeaseId",
                table: "LeaseVersions",
                columns: new[] { "TenantId", "LeaseId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaseRevisions");

            migrationBuilder.DropTable(
                name: "LeaseSignatures");

            migrationBuilder.DropTable(
                name: "LeaseVersions");

            migrationBuilder.DropTable(
                name: "Leases");

            migrationBuilder.DropTable(
                name: "LeaseTemplates");
        }
    }
}
