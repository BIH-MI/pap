using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class AddOperationsPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // worker status and control for administrator roles (those that may manage global roles);
            // effective only together with the system administrator flag
            migrationBuilder.Sql("""
                INSERT INTO "PAP"."RoleClaim" ("RoleId", "ClaimType", "ClaimValue")
                SELECT r."Id", 'Permission', p.permission
                FROM "PAP"."Role" r
                CROSS JOIN (VALUES ('Permission.Operations.View'), ('Permission.Operations.Control')) AS p(permission)
                WHERE EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" rc
                        WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission' AND rc."ClaimValue" = 'Permission.Roles.Update')
                  AND NOT EXISTS (
                        SELECT 1 FROM "PAP"."RoleClaim" rc
                        WHERE rc."RoleId" = r."Id" AND rc."ClaimType" = 'Permission' AND rc."ClaimValue" = p.permission);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM "PAP"."RoleClaim"
                WHERE "ClaimType" = 'Permission'
                  AND "ClaimValue" IN ('Permission.Operations.View', 'Permission.Operations.Control');
                """);
        }
    }
}
