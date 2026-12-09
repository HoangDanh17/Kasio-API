using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddListingsAndViewingRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    ListingID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomID = table.Column<Guid>(type: "uuid", nullable: false),
                    PropertyID = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PendingReview"),
                    CurrentRevisionID = table.Column<Guid>(type: "uuid", nullable: true),
                    PendingRevisionID = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedByUserID = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Listings", x => x.ListingID);
                    table.ForeignKey(
                        name: "FK_Listings_Properties_PropertyID",
                        column: x => x.PropertyID,
                        principalTable: "Properties",
                        principalColumn: "PropertyID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingRevisions",
                columns: table => new
                {
                    ListingRevisionID = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingID = table.Column<Guid>(type: "uuid", nullable: false),
                    RevisionNo = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Rent = table.Column<long>(type: "bigint", nullable: false),
                    Deposit = table.Column<long>(type: "bigint", nullable: false),
                    Area = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    AddressHidden = table.Column<bool>(type: "boolean", nullable: false),
                    Amenities = table.Column<string[]>(type: "text[]", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PendingReview"),
                    RejectReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ReviewedByUserID = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingRevisions", x => x.ListingRevisionID);
                    table.ForeignKey(
                        name: "FK_ListingRevisions_Listings_ListingID",
                        column: x => x.ListingID,
                        principalTable: "Listings",
                        principalColumn: "ListingID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ListingRevisions_Users_ReviewedByUserID",
                        column: x => x.ReviewedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ViewingRequests",
                columns: table => new
                {
                    ViewingRequestID = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantID = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingID = table.Column<Guid>(type: "uuid", nullable: false),
                    SeekerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SeekerPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DesiredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "New"),
                    HandledByUserID = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViewingRequests", x => x.ViewingRequestID);
                    table.ForeignKey(
                        name: "FK_ViewingRequests_Listings_ListingID",
                        column: x => x.ListingID,
                        principalTable: "Listings",
                        principalColumn: "ListingID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ViewingRequests_Tenants_TenantID",
                        column: x => x.TenantID,
                        principalTable: "Tenants",
                        principalColumn: "TenantID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ViewingRequests_Users_HandledByUserID",
                        column: x => x.HandledByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingPhotos",
                columns: table => new
                {
                    ListingPhotoID = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingRevisionID = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsCover = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingPhotos", x => x.ListingPhotoID);
                    table.ForeignKey(
                        name: "FK_ListingPhotos_ListingRevisions_ListingRevisionID",
                        column: x => x.ListingRevisionID,
                        principalTable: "ListingRevisions",
                        principalColumn: "ListingRevisionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ListingPhotos_ListingRevisionID_SortOrder",
                table: "ListingPhotos",
                columns: new[] { "ListingRevisionID", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ListingRevisions_ListingID_RevisionNo",
                table: "ListingRevisions",
                columns: new[] { "ListingID", "RevisionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ListingRevisions_ReviewedByUserID",
                table: "ListingRevisions",
                column: "ReviewedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ListingRevisions_Status",
                table: "ListingRevisions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CreatedByUserID",
                table: "Listings",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_PropertyID",
                table: "Listings",
                column: "PropertyID");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_RoomID",
                table: "Listings",
                column: "RoomID",
                unique: true,
                filter: "\"Status\" <> 'Closed'");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_TenantID_Status",
                table: "Listings",
                columns: new[] { "TenantID", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ViewingRequests_HandledByUserID",
                table: "ViewingRequests",
                column: "HandledByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ViewingRequests_ListingID",
                table: "ViewingRequests",
                column: "ListingID");

            migrationBuilder.CreateIndex(
                name: "IX_ViewingRequests_TenantID_Status_CreatedAt",
                table: "ViewingRequests",
                columns: new[] { "TenantID", "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListingPhotos");

            migrationBuilder.DropTable(
                name: "ViewingRequests");

            migrationBuilder.DropTable(
                name: "ListingRevisions");

            migrationBuilder.DropTable(
                name: "Listings");
        }
    }
}
