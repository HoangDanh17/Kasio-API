using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kasio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantScopedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Roles_RoleName",
                table: "Roles");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantID",
                table: "Roles",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName_System",
                table: "Roles",
                column: "RoleName",
                unique: true,
                filter: "\"TenantID\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_TenantID",
                table: "Roles",
                column: "TenantID");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_TenantID_RoleName",
                table: "Roles",
                columns: new[] { "TenantID", "RoleName" },
                unique: true,
                filter: "\"TenantID\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Roles_RoleName_System",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_TenantID",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_TenantID_RoleName",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "TenantID",
                table: "Roles");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);
        }
    }
}
