using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Staging
{
    /// <inheritdoc />
    public partial class PayLoadJsonJsonB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "PAP"."StagingProposal"
                ALTER COLUMN "PayloadJson"
                TYPE jsonb
                USING "PayloadJson"::jsonb;
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "PAP"."StagingProposal"
                ALTER COLUMN "PayloadJson"
                TYPE text
                USING "PayloadJson"::text;
            """);
        }
    }
}
