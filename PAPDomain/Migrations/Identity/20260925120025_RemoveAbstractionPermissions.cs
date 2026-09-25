using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class RemoveAbstractionPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM "PAP"."RoleClaim"
                WHERE "ClaimType" = 'Permission'
                  AND "ClaimValue" IN (
                    'Permission.Abstractions.Create',
                    'Permission.Abstractions.View',
                    'Permission.Abstractions.Delete');

                DELETE FROM "PAP"."UserClaim"
                WHERE "ClaimType" = 'Permission'
                  AND "ClaimValue" IN (
                    'Permission.Abstractions.Create',
                    'Permission.Abstractions.View',
                    'Permission.Abstractions.Delete');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Removed permission assignments cannot be reconstructed without their original owners.
        }
    }
}
